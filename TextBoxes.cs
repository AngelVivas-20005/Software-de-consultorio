using Raylib_cs;
using System.Numerics;
using System.Text;
using System.IO;

class TextBoxes {
    public Raylib_cs.Rectangle rect;
    public string name;
    public string info;
    public bool clicked;
    public int maxLenght;
    public int cursorPos;
    public int fontSize;
    public int padding;
    public int cursorLine;
    public int cursorCharInLine;
    public float lineSpacing;
    public float cursorBlinkTime;
    public List<string>_wrappedLines = new List<string>();
    

    public TextBoxes(Raylib_cs.Rectangle rect, string name, string info) {
        this.rect = rect;
        this.name = name;
        this.info = info;
        this.clicked = false;
        this.maxLenght = 400;
        this.cursorPos = 0;
        this.cursorBlinkTime = 0;
        this.fontSize = 18;
        this.padding = 6;
        this.lineSpacing = 1.2f;
        this.cursorLine = 0;
        this.cursorCharInLine = 0;
        this._wrappedLines.Add(info);        
    }

    public void Update() {

        if (Raylib.IsMouseButtonPressed(MouseButton.Left)) {
            clicked = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), rect);
            
            if (clicked) {
                UpdateCursorPositionFromMouse();
            }

        }

        if (!clicked) {
             return;
        }

        int key = Raylib.GetCharPressed();

        while (key > 0) {

            if (info.Length < maxLenght) {
                info = info.Insert(cursorPos, ((char)key).ToString());
                cursorPos++;
                ProcessWordWrap();
            }

            key = Raylib.GetCharPressed();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Delete) && cursorPos < info.Length) {
            info = info.Remove(cursorPos, 1);
            ProcessWordWrap();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Backspace) && cursorPos > 0) {
            info = info.Remove(cursorPos - 1, 1);
            cursorPos--;
            ProcessWordWrap();
        }

        HandleArrowKeyNavigation();

        // Update cursor blink
        cursorBlinkTime += Raylib.GetFrameTime();
        if (cursorBlinkTime >= 1.0f) {
            cursorBlinkTime = 0;
        }

    }

    private void HandleArrowKeyNavigation() {

        if (Raylib.IsKeyPressed(KeyboardKey.Left)) {
            if (cursorCharInLine > 0) {
                cursorCharInLine--;
            }
            if (cursorCharInLine <= 0 && cursorLine > 0) {
                cursorLine--;
                cursorCharInLine = _wrappedLines[cursorLine].Length;
            }
            UpdateGlobalCursorPos();
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Right)) {
            if (cursorCharInLine < _wrappedLines[cursorLine].Length) {
                cursorCharInLine++;
            }
            if (cursorCharInLine >= _wrappedLines[cursorLine].Length && cursorLine < _wrappedLines.Count - 1) {
                cursorLine++;
                cursorCharInLine = 0;
            }
            UpdateGlobalCursorPos();
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Up) && cursorLine > 0) {
            cursorLine--;
            cursorCharInLine = Math.Min(cursorCharInLine, _wrappedLines[cursorLine].Length);
            UpdateGlobalCursorPos();
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Down) && cursorLine < _wrappedLines.Count - 1) {
            cursorLine++;
            cursorCharInLine = Math.Min(cursorCharInLine, _wrappedLines[cursorLine].Length);
            UpdateGlobalCursorPos();
        }
    }

    private void UpdateCursorPositionFromMouse() {
        Vector2 mousePos = Raylib.GetMousePosition();
        float relativeX = mousePos.X - rect.X - padding;
        float relativeY = mousePos.Y - rect.Y - padding;
    
    // Handle empty text case
        if (_wrappedLines.Count == 0) {
            cursorLine = 0;
            cursorCharInLine = 0;
            cursorPos = 0;
            return;
        }
    
        int lineIndex = (int)(relativeY / (fontSize * lineSpacing));
        lineIndex = Math.Clamp(lineIndex, 0, _wrappedLines.Count - 1);
        
        string line = _wrappedLines[lineIndex];
        int charInLine = 0;
        float currentWidth = 0;
    
        for (int i = 0; i < line.Length; i++) {
            float charWidth = Raylib.MeasureText(line[i].ToString(), fontSize);

            if (currentWidth + charWidth / 2 > relativeX) {
                break;
            }
            charInLine++;
            currentWidth += charWidth;
        }
        
        cursorLine = lineIndex;
        cursorCharInLine = charInLine;
        UpdateGlobalCursorPos();
    }

    

    private void UpdateGlobalCursorPos() {
    cursorPos = 0;
    
    // Add lengths of all previous lines
    for (int i = 0; i < cursorLine; i++) {
        cursorPos += _wrappedLines[i].Length;
        
        // Add 1 for the newline character if it's not the last line
        if (i < _wrappedLines.Count - 1 && info.Length > cursorPos && info[cursorPos] == '\n') {
            cursorPos++;
        }
    }
    
    // Add the position within the current line
    cursorPos += cursorCharInLine;
    
    // Ensure cursorPos doesn't exceed the text length
    cursorPos = Math.Clamp(cursorPos, 0, info.Length);
}

    public void ProcessWordWrap() {
    _wrappedLines.Clear();

    if (string.IsNullOrEmpty(info)) {
        _wrappedLines.Add("");
        return;
    }

    float maxWidth = rect.Width - 2 * padding;
    StringBuilder currentLine = new StringBuilder();
    float currentWidth = 0;

    string[] words = info.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries);
    
    foreach (string word in words) {
        float wordWidth = Raylib.MeasureTextEx(Util.customFont, word, fontSize, 1f).X;
        float spaceWidth = Raylib.MeasureTextEx(Util.customFont, " ", fontSize, 1f).X;

        if (currentLine.Length == 0) {
            // First word in line
            if (wordWidth <= maxWidth) {
                currentLine.Append(word);
                currentWidth = wordWidth;
            } else {
                // Handle very long word
                SplitLongWord(word, maxWidth);
            }
        } else {
            // Subsequent words
            if (currentWidth + spaceWidth + wordWidth <= maxWidth - 35) {
                currentLine.Append(" ").Append(word);
                currentWidth += spaceWidth + wordWidth;
            } else {
                // Wrap to new line
                _wrappedLines.Add(currentLine.ToString());
                currentLine.Clear();
                currentWidth = 0;
                
                if (wordWidth <= maxWidth - 20) {
                    currentLine.Append(word);
                    currentWidth = wordWidth;
                } else {
                    SplitLongWord(word, maxWidth);
                }
            }
        }
    }

    // Add the last line
    if (currentLine.Length > 0) {
        _wrappedLines.Add(currentLine.ToString());
    }

    UpdateCursorLineAndPosition();
}

private void SplitLongWord(string word, float maxWidth) {
    int startIdx = 0;
    while (startIdx < word.Length) {
        int endIdx = startIdx;
        float segmentWidth = 0;
        
        // Find the largest substring that fits
        while (endIdx < word.Length) {
            char c = word[endIdx];
            float charWidth = Raylib.MeasureTextEx(Util.customFont, c.ToString(), fontSize, 1f).X;
            
            if (segmentWidth + charWidth > maxWidth && endIdx > startIdx) {
                break;
            }
            
            segmentWidth += charWidth;
            endIdx++;
        }
        
        if (endIdx == startIdx) endIdx++; // Ensure progress
        
        _wrappedLines.Add(word.Substring(startIdx, endIdx - startIdx));
        startIdx = endIdx;
    }
}

    private void UpdateCursorLineAndPosition() {
    int remainingChars = cursorPos;
    cursorLine = 0;
    cursorCharInLine = 0;

    for (int i = 0; i < _wrappedLines.Count; i++) {
        int lineLength = _wrappedLines[i].Length;
        
        if (remainingChars <= lineLength) {
            cursorLine = i;
            cursorCharInLine = remainingChars;
            break;
        }
        
        remainingChars -= lineLength;
        
        // Check if there's a newline character after this line
        if (remainingChars > 0 && info.Length > cursorPos - remainingChars && 
            info[cursorPos - remainingChars] == '\n') {
            remainingChars--;
        }
    }

    // Clamp values to ensure they're valid
    cursorLine = Math.Clamp(cursorLine, 0, _wrappedLines.Count - 1);
    cursorCharInLine = Math.Clamp(cursorCharInLine, 0, _wrappedLines[cursorLine].Length);
}

    
    public void Draw() {
    // Draw background and border
    Raylib.DrawRectangleRec(rect, Raylib_cs.Color.White);
    Raylib.DrawRectangleLinesEx(rect, 2, Raylib_cs.Color.Black);

    // Enable scissor mode to strictly clip content
    Raylib.BeginScissorMode(
        (int)rect.X + padding,  // Start from padding instead of +1
        (int)rect.Y + padding,
        (int)rect.Width + 10,  // Account for both paddings
        (int)rect.Height + 10
    ); 

    // Draw text
    if (_wrappedLines.Count == 1 && !clicked && _wrappedLines[0].Length == 0 && name != "Foto") {
        Raylib.DrawTextEx(Util.customFont, "Ingrese la informacion", 
                        new Vector2((int)rect.X + padding, (int)rect.Y + padding), 
                        fontSize, 1.0f, Raylib_cs.Color.Black);
    } else {
        for (int i = 0; i < _wrappedLines.Count; i++) {
            float yPos = rect.Y + padding + (i * fontSize * lineSpacing);
            if (yPos + fontSize > rect.Y + rect.Height) break;
            
            Raylib.DrawTextEx(Util.customFont, _wrappedLines[i], 
                            new Vector2((int)rect.X + padding, (int)yPos), 
                            fontSize, 1.0f, Raylib_cs.Color.Black);
        }
    }

    // Draw cursor
    if (clicked && cursorBlinkTime < 0.5f) {
        int cursorX = (int)rect.X + padding;
        int cursorY = (int)(rect.Y + padding + (cursorLine * fontSize * lineSpacing));

        if (cursorLine >= 0 && cursorLine < _wrappedLines.Count) {
            string line = _wrappedLines[cursorLine];
            if (cursorCharInLine > 0 && cursorCharInLine <= line.Length) {
                string textBeforeCursor = line.Substring(0, cursorCharInLine);
                cursorX += (int)Raylib.MeasureTextEx(Util.customFont, textBeforeCursor, fontSize, 1f).X;
            }
        }

        cursorX = Math.Clamp(cursorX, (int)rect.X + padding, (int)(rect.X + rect.Width - padding));
        Raylib.DrawLine(cursorX, cursorY, cursorX, cursorY + fontSize, Raylib_cs.Color.Black);
    }

    Raylib.EndScissorMode();
}
     
    public void DrawInfoName() {
        int Width = (int)Raylib.MeasureTextEx(Util.customFont, name, 24, (float)1.2f).X;
        int infoX = (int)rect.X + ((int)rect.Width - Width) / 2;
        Raylib.DrawTextEx(Util.customFont, name, new Vector2(infoX, (int)(rect.Y - 30)), 24, (float)1.2f, Raylib_cs.Color.Black);
    }
}