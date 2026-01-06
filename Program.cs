using System.Net;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Raylib_cs;


class Program {

    //Variables comunes
    public static int mode = -1, page = 0;
    public static int encounter = 1;
    public static string filePath = "" , consultasPath = "";
    public static string date = "", time = "";
    public static bool canSave = true;
    public static List<string[]> userInformation = new List<string[]>();
    public static List<string[]> upcomingInformation = new List<string[]>();
    public static List<Raylib_cs.Rectangle> eraseRecs = new List<Raylib_cs.Rectangle>();
    public static DateTime now;

    //Variables especiales (inicializadas)
    public static Raylib_cs.Color black = Raylib_cs.Color.Black;
    public static Texture2D userImage;
    public static Raylib_cs.Rectangle home;
    public static Raylib_cs.Rectangle cleanUser = new Raylib_cs.Rectangle(115, 37, 110, 30);
    public static Raylib_cs.Rectangle cleanConsulta = new Raylib_cs.Rectangle(133, 370, 110, 30);
    public static Raylib_cs.Rectangle left = new Raylib_cs.Rectangle(40, 545, 40, 40);
    public static Raylib_cs.Rectangle right = new Raylib_cs.Rectangle(1200, 545, 40, 40);
    public static Raylib_cs.Rectangle[] suggestionBoxes = new Raylib_cs.Rectangle[4];
    public static Raylib_cs.Rectangle[] suggestionBoxesCI = new Raylib_cs.Rectangle[12];
    public static Raylib_cs.Rectangle[] suggestionBoxesName = new Raylib_cs.Rectangle[12];

    //Menu principal
    public static Raylib_cs.Rectangle[] menuBoxes = {
                                                    new Raylib_cs.Rectangle(20, 322, 400, 60),
                                                    new Raylib_cs.Rectangle(440, 322, 400, 60),
                                                    new Raylib_cs.Rectangle(860, 322, 400, 60),
                                                    };

    //Llenado de consulta
    public static TextBoxes[] boxes = {
                                      new TextBoxes(new Raylib_cs.Rectangle(60, 110, 220, 30), "Cedula de identidad", ""),
                                      new TextBoxes(new Raylib_cs.Rectangle(320, 110, 220, 30), "Apellidos",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(550, 110, 220, 30), "Nombres",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(780, 110, 220, 30), "Telefono Celular", ""),
                                      new TextBoxes(new Raylib_cs.Rectangle(320, 190, 220, 30), "Telefono Casa (Opcional)",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(550, 190, 450, 60), "Direccion de residencia",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(1047, 70, 170, 170), "Foto",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(132,410, 750, 50), "Sintomas",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(132,500, 750, 50), "Diagnostico",""),
                                      new TextBoxes(new Raylib_cs.Rectangle(132,590, 750, 50), "Receta Medica","")
                                      };

    //Busqueda de pacientes
    public static TextBoxes[] searchBoxes = {
                                            new TextBoxes(new Raylib_cs.Rectangle(390, 140, 245, 30), "Busqueda por cedula", ""),
                                            new TextBoxes(new Raylib_cs.Rectangle(660, 140, 245, 60), "Busqueda por nombre",""),
                                            };

    //Menu de consultas del paciente
    public static TextBoxes[] registerBoxes = {
                                              new TextBoxes(new Raylib_cs.Rectangle(550, 360, 182, 30), "Ingresa la fecha deseada", ""),
                                              new TextBoxes(new Raylib_cs.Rectangle(145, 440, 985, 60), "Sintomas",""),
                                              new TextBoxes(new Raylib_cs.Rectangle(145, 535, 985, 60), "Diagnostico",""),
                                              new TextBoxes(new Raylib_cs.Rectangle(145, 630, 985, 60), "Receta Medica","")
                                              };

    //Menu de agendar consultas
    public static TextBoxes[] upcomingDateBoxes = {
                                                  new TextBoxes(new Raylib_cs.Rectangle(540, 360, 202, 30), "Ingresa la fecha de la consulta", ""),
                                                  new TextBoxes(new Raylib_cs.Rectangle(540, 440, 202, 60), "Turno de la consulta",""),
                                                  };

    //Menu de proximas consultas
    public static Raylib_cs.Rectangle[] upcomingDates = {
                                                        new Raylib_cs.Rectangle(Raylib.GetScreenWidth()/2 - 300/2, 220, 300, 80),
                                                        new Raylib_cs.Rectangle(Raylib.GetScreenWidth()/2 - 300/2, 320, 300, 80),
                                                        };

    //Funcion principal
    public static void Main() {

        //Inicializa la ventanA
        Raylib.InitWindow(1280, 720, "Consultas Raul Martinez");
        Raylib.SetTargetFPS(60);

        //Loop principal
        while (!Raylib.WindowShouldClose()) {

            Raylib.ClearBackground(Raylib_cs.Color.White);
            now = DateTime.Now;
            date = now.ToString("dd/M/yyy");
            time = now.ToString("hh:mm:ss");
            Raylib.BeginDrawing();

            //menu principal
            if (mode == -1) {
                //Recarga la direccion por si se crean nuevos archivos los muestre de inmediato
                GetFiles.Refresh();

                //Imprime todas las opciones
                int cont = 0;
                foreach (Raylib_cs.Rectangle rect in menuBoxes) {

                    Raylib.DrawRectangleRoundedLines(menuBoxes[cont], 0.5f, 2, black);
                    string text = cont == 0 ? "Nueva consulta" : cont == 1 ? "Buscar pacientes" : cont == 2 ? "Proximas Consultas" : "";
                    Raylib.DrawTextEx(Util.customFont, text,
                                      new Vector2(CenterInformation(text, (int)menuBoxes[cont].X, (int)menuBoxes[cont].Width, 32), menuBoxes[cont].Y + 14),
                                      32,
                                      1.0f,
                                      black);
                    cont++;

                }

                //Limpia las cajas de informacion entre cada menu
                foreach (TextBoxes box in boxes) {
                    box.info = "";
                    box._wrappedLines.Clear();
                    box._wrappedLines.Add("");
                }

                CheckMenusCollision();
            }

            //menu de agregar consultas
            if (mode == 0) {
                DrawTitles();
                canSave = true;

                //Cuadros de agregar consulta
                foreach (TextBoxes box in boxes) {
                    box.DrawInfoName();//Imprime los titulos
                    box.Update();//Actualiza la informacion en el cuadro en caso de estar seleccionado
                    box.Draw();//Dibuja los cuadros

                    //Hace todo lo relacionado con el cuadro de cedula (permitir subir una foto o mostrar sugerencias)
                    if(box.name == "Cedula de identidad" && box.info.Length != 8) {
                        canSave = false;

                        if(box.clicked == true) {

                            List<String>cedulas = GetFiles.Archives;//Consigue el nombre de todos los archivos de texto que hayan(llevan la cedula del cliente)
                            Util.hasMatched = false;
                            Util.showSuggestions = true;//Bool que activa si se pueden mostrar sugerencias o no
                            Util.matches.Clear();

                            //Hace lo relacionado con conseguir cedulas que contengan lo ingresado al cuadrado
                            foreach (string cedula in cedulas) {

                                if (cedula.Contains(box.info, StringComparison.OrdinalIgnoreCase) && box.info != "") {

                                    foreach (string match in Util.matches) {
                                        if (cedula == match) { Util.hasMatched = true;}
                                    }

                                    if (Util.hasMatched == false) {
                                        string aux = cedula.Replace(".txt", "");
                                        Util.matches.Add(aux);
                                    }                                 
                                }
                            }

                            //Imprime las sugerencias
                            int count = 0;
                            foreach (string match in Util.matches) {
                                    Raylib.DrawRectangleRoundedLines(suggestionBoxes[count] = new Raylib_cs.Rectangle(Util.suggestions.X, Util.suggestions.Y + (count * 28), 221, 22), 0.5f, 2, black);
                                    Raylib.DrawTextEx(Util.customFont, match,
                                                      new Vector2(CenterInformation(match, (int)Util.suggestions.X, 221, 20), (Util.suggestions.Y + 2) + (count * 28)),
                                                      20,
                                                      (float)1.0f, 
                                                      black);
                                    count++;

                                    if (count >= 4) {
                                        break;
                                    }
                            
                            }
                            
                        }  

                        //Si esta activo el cuadrado el verifica que se presione alguna sugerencia y de ser asi carga la informacion previamente guardada
                        int countaux = 0;
                        if (Util.showSuggestions) {

                            foreach (Raylib_cs.Rectangle rect in suggestionBoxes) {

                                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), suggestionBoxes[countaux])) {

                                    filePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".txt"));
                                    string[] userInfo = File.ReadAllLines(filePath);

                                    boxes[0]._wrappedLines[0] = boxes[0].info = userInfo[0];
                                    boxes[1]._wrappedLines[0] = boxes[1].info = userInfo[1];
                                    boxes[2]._wrappedLines[0] = boxes[2].info = userInfo[2];
                                    boxes[3]._wrappedLines[0] = boxes[3].info = userInfo[3];
                                    boxes[4]._wrappedLines[0] = boxes[4].info = userInfo[4];
                                    boxes[5]._wrappedLines[0] = boxes[5].info = userInfo[5];
                                    boxes[6].info = ".";

                                    if (userInfo[6] != "") {
                                        string imagePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".png"));
                                        userImage = Raylib.LoadTexture(imagePath);
                                    }
                                    Util.showSuggestions = false;

                                }

                            countaux++;
                            }
                        }
                    }

                    //ignora si el usuario tiene foto o no (es opcional tener una)
                    if(box.info == "" && box.name != "Foto") {
                        canSave = false;
                    }

                    //Si es una cedula valida permite guardar una foto y la copia a la carpeta de informacion del programa
                    if (boxes[0].info.Length == 8) {

                        if (box.name == "Foto" && Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), box.rect)) {
                            Util.copyPath = PathHelper.GetResourcePath(Path.Combine("Consultas", boxes[0].info + ".png"));
                            string imagePath = NativeFileDialog.GetFilePath();

                            if (imagePath != null) {
                                Console.WriteLine("Selected File: " + imagePath + "\n" + Util.copyPath);
                                File.Copy(imagePath, Util.copyPath, true);
                                box.info = Util.copyPath;
                                userImage = Raylib.LoadTexture(Util.copyPath);
                            }
                            else {
                                Console.WriteLine("No file selected.");
                            }
                        }
                    }
                  
                    //Si la imagen existe la muestrA
                    if (box.name == "Foto" && box.info != "") {
                        Raylib.DrawTexturePro(userImage,new Raylib_cs.Rectangle(0, 0 , userImage.Width, userImage.Height), box.rect, Vector2.Zero, 0f, Raylib_cs.Color.White);
                    }

                }
               

                if (canSave) {
                    SaveInformation(0);//Funcion que guarda o crea el archivo de texTo

                }

                CheckMenusCollision();
            }

        //menu de busqueda de pacientes o consultas
        if (mode == 1) {
            userInformation.Clear();
            Raylib.DrawTextEx(Util.customFont, "Busqueda de pacientes o consultas",
                              new Vector2(CenterInformation("Busqueda de pacientes o consultas", 20, 1240, 50), 30),
                              50,
                              (float)1.0f,
                              black);

            //Cuadros de busqueda segun los requerimientos
            foreach (TextBoxes box in searchBoxes) {
                box.DrawInfoName();//Imprime los titulos
                box.Update();//Actualiza la informacion en los cuadros
                box.Draw();//Imprime los cuadros

                //Verifica si se presiono el boton de "Buscar por cedula" y lo activa
                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), box.rect) && box.name == "Busqueda por cedula") {
                    Util.showSuggestionsCI = true;
                    Util.showSuggestionsName = false;
                    Util.showSuggestionsDate = false;
                } 

                //Verifica si se presiono el boton de "Buscar por cedula" y lo activa
                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), box.rect) && box.name == "Busqueda por nombre") {
                    Util.showSuggestionsName = true;
                    Util.showSuggestionsCI = false;
                    Util.showSuggestionsDate = false;
                }


                //Busqueda por cedula
                if (box.name == "Busqueda por cedula" && Util.showSuggestionsCI) {

                    List<String>cedulas = GetFiles.Archives;
                    Util.hasMatched = false;
                    Util.matches.Clear();

                    //El siguiente bloque de codigo busca similitudes entre la informacion ingresada y los clientes existentes
                    foreach (string cedula in cedulas) {

                        if (cedula.Contains(box.info, StringComparison.OrdinalIgnoreCase) && box.info != "" ) {

                            foreach (string match in Util.matches) {

                                if (cedula == match) {
                                    Util.hasMatched = true;
                                }

                            }

                            if (Util.hasMatched == false) {
                                    string aux = cedula.Replace(".txt", "");
                                    Util.matches.Add(aux);
                            }                                 
                        }
                    }

                    //Imprime las que coinciden
                    int count = 0;
                    foreach (string match in Util.matches) {
                        Raylib.DrawRectangleRoundedLines(suggestionBoxesCI[count] = new Raylib_cs.Rectangle(box.rect.X, (box.rect.Y + box.rect.Height + 4) + (count * 28), 245, 22), 0.5f, 2, black);
                        Raylib.DrawTextEx(Util.customFont, match, new Vector2(CenterInformation(match, (int)box.rect.X, 245, 20), (box.rect.Y + box.rect.Height + 5) + (count * 28)), 20, (float)1.0f, black);
                        count++;

                        if (count >= 12) {
                            break;
                        }
                    
                    }

                    //Verifica si alguna de las sugerencias se selecciono
                    int countaux = 0;
                    if (Util.showSuggestionsCI) {
                        foreach (Raylib_cs.Rectangle rect in suggestionBoxesCI) {
                            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), suggestionBoxesCI[countaux])) {

                                filePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".txt"));//Abre la direccion del archivo de texto con la informacion
                                string[] aux = File.ReadAllText(filePath).Split("Encounter");//Abre el archivo y separa las consultas

                                //Guarda toda la informacion del usuario para manejarla luego 
                                for (int i = 0; i < aux.Length; i++) {
                                    userInformation.Add(aux[i].Split("\n"));
                                }

                                string[] userInfo = File.ReadAllLines(filePath);                              
                                UpdateInformationBoxes(userInfo);                             

                                if (userInfo[6] != "") {
                                    string imagePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".png"));
                                    userImage = Raylib.LoadTexture(imagePath);
                                }

                                Util.showSuggestionsCI = false;
                                mode = 2;
                            }
                        countaux++;
                        }
                    }
                }

                //busqueda por nombre
                if (box.name == "Busqueda por nombre" && Util.showSuggestionsName) {
                    Console.WriteLine("HOLAAA");
                    List<String>users = GetFiles.Archives;
                    List<String>userArchive = [];
                    Util.hasMatched = false;
                    Util.matches.Clear();

                    //El siguiente bloque de codigo busca similitudes entre la informacion ingresada y los clientes existentes
                    foreach (string user in users) {

                        string[] aux = File.ReadAllLines(Path.Combine(Util.normalizedBinPath, "Consultas", user));
                        string fullName = aux[1] + " " + aux[2];//crea el nombre completo (no se para que XD)
                        string[] lastName = aux[1].Split(" ");//Primer apellido
                        string[] name = aux[2].Split(" ");//Segundo apellido
                        string showedName = lastName[0] + " " + name[0];//Crea el nombre que se muestra en la sugerencia


                        if (fullName.Contains(box.info, StringComparison.OrdinalIgnoreCase) && box.info != "" ) {

                            foreach (string match in Util.matches) {

                                if (user == match) {
                                    Util.hasMatched = true;
                                }

                            }

                            if (Util.hasMatched == false) {
                                Util.matches.Add(showedName);
                                userArchive.Add(user);
                            }                                 
                        }
                    }

                    //Imprime las que coinciden
                    int count = 0;
                    foreach (string match in Util.matches) {
                        Raylib.DrawRectangleRoundedLines(suggestionBoxesName[count] = new Raylib_cs.Rectangle(box.rect.X, (box.rect.Y + box.rect.Height + 4) + (count * 28), 245, 22), 0.5f, 2, black);
                        Raylib.DrawTextEx(Util.customFont, match, new Vector2(CenterInformation(match, (int)box.rect.X, 245, 18), (box.rect.Y + box.rect.Height + 5) + (count * 28)), 18, (float)1.0f, black);
                        count++;

                        if (count >= 12) {
                            break;
                        }
                    
                    }

                    //Verifica si alguna de las sugerencias se selecciono
                    int countaux = 0;
                    if (Util.showSuggestionsName) {
                        foreach (Raylib_cs.Rectangle rect in suggestionBoxesName) {
                            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), suggestionBoxesName[countaux])) {

                                filePath = Path.Combine(Util.normalizedBinPath, "Consultas", userArchive[countaux]);//Crea la direccion al archivo de texto con la informacion
                                string[] userInfo = File.ReadAllLines(filePath);
                                string[] aux = File.ReadAllText(filePath).Split("Encounter");

                                for (int i = 0; i < aux.Length; i++) {
                                    userInformation.Add(aux[i].Split("\n"));
                                }

                                UpdateInformationBoxes(userInfo);

                                if (userInfo[6] != "") {
                                    string imagePath = Path.Combine(Util.normalizedBinPath, "Consultas", userArchive[countaux].Replace(".txt", "") + ".png");
                                    userImage = Raylib.LoadTexture(imagePath);
                                }

                                Util.showSuggestionsName = false;
                                mode = 2;
                            }
                        countaux++;
                        }
                    }  
                }
            }    

        CheckMenusCollision();
        }

        //Menu del paciente donde se muestra su informacion y sus consultas pasadas
        if (mode == 2) {
            List<int>encounters = new List<int>();


            if (userInformation.Count() == 2) {
                Console.WriteLine("AAA");
            }
            //Permite avanzar entre antiguo y nuevo
            if (encounter > 1 && encounter < userInformation.Count - 1) {

                Raylib.DrawTexturePro(Util.left, new Raylib_cs.Rectangle(0, 0, 13, 11), left, Vector2.Zero, 0, Raylib_cs.Color.White);
                Raylib.DrawTexturePro(Util.right, new Raylib_cs.Rectangle(0, 0, 13, 11), right, Vector2.Zero, 0, Raylib_cs.Color.White);

                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), left)) {
                    encounter--;
                }

                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), right)) {
                    encounter++;
                }

            }
            

            //Permite avanzar solo a mas antiguo
            if (encounter  == userInformation.Count() - 1 && userInformation.Count() > 2) {
                Raylib.DrawTexturePro(Util.left, new Raylib_cs.Rectangle(0, 0, 13, 11), left, Vector2.Zero, 0, Raylib_cs.Color.White);

                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), left)) {
                    encounter--;
                }
            }

            //Permite avanzar solo a mas reciente
            if (encounter  == 1 && userInformation.Count() > 2) {
                Raylib.DrawTexturePro(Util.right, new Raylib_cs.Rectangle(0, 0, 13, 11), right, Vector2.Zero, 0, Raylib_cs.Color.White);

                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), right)) {
                    encounter++;
                }
            }

            //imprime la fecha y la informacion correspondiente a la consulta que se encuentra viendo
            Raylib.DrawTextEx(Util.customFont, userInformation[encounter][1], new Vector2(835, 405), 22, 1.0f, black);
            registerBoxes[1].info = userInformation[encounter][3];
            registerBoxes[2].info = userInformation[encounter][4];
            registerBoxes[3].info = userInformation[encounter][5];

            //Imprime y arregla la informacion de la persona seleccionada segun la busqueda
            for (int i = 0; i < 7; i++) {
                boxes[i].DrawInfoName();
                boxes[i].ProcessWordWrap();
                boxes[i].Draw();
                if (boxes[i].name == "Foto" && boxes[i].info != "") {
                    Raylib.DrawTexturePro(userImage,new Raylib_cs.Rectangle(0, 0 , userImage.Width, userImage.Height), boxes[i].rect, Vector2.Zero, 0f, Raylib_cs.Color.White);
                }
            }

            //Cuadrados de informacion de las consultas
            foreach (TextBoxes info in registerBoxes) {
                info.DrawInfoName();//Imprime los titulos
                info.ProcessWordWrap();//Ordena la informacion para que no haga overflow

                //Permite ingresar una fecha para buscar por aproximacion
                if (info.name == "Ingresa la fecha deseada") {
                    info.Update();
                }
                info.Draw();//Imprime los cuadrados
                
                //Activa la busqueda por fecha aproximada
                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), info.rect) && info.name == "Ingresa la fecha deseada") {
                    Util.showSuggestionsDate = true;
                }

                //Busca en el archivo de la persona fechas que contengan lo que este en el cuadro
                if (Util.showSuggestionsDate) {
                    int encounterTime = 0;
                    Util.matches.Clear();

                    foreach (string[] user in userInformation) {
                        Util.hasMatched = false;

                        if (user[1].Contains(info.info) && info.info != "" ) {

                            foreach (string match in Util.matches) {
                                if (user[1] == match) { Util.hasMatched = true; }

                            }

                            if (Util.hasMatched == false) {
                                Util.matches.Add(user[1]);
                                Console.WriteLine(encounterTime);
                                encounters.Add(encounterTime);
                            }                                 
                        }

                        encounterTime++;
                    }
                    
                    //Imprime las que coinciden
                    int count = 0;
                    foreach (string match in Util.matches) {

                        Raylib.DrawRectangleRoundedLines(suggestionBoxesName[count] = new Raylib_cs.Rectangle((info.rect.X + info.rect.Width + 4) + (count * 119), info.rect.Y, 115, 30), 0.5f, 2, Raylib_cs.Color.DarkPurple);
                        Raylib.DrawTextEx(Util.customFont, match,
                                          new Vector2(CenterInformation(match, (int)(info.rect.X + info.rect.Width + 4) + (count * 119), 110, 18), info.rect.Y + 7),
                                          18,
                                          (float)1.0f,
                                          black);
                        count++;

                        if (count >= 3) {
                            break;
                        }
                    
                    }

                    //Verifica si alguna de las sugerencias se selecciono
                    int countaux = 0;
                    int aux = 0;
                    foreach (Raylib_cs.Rectangle rect in suggestionBoxesName) {
                        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), suggestionBoxesName[countaux])) {
                            
                            foreach (string[] dates in userInformation) {
                                if (dates[1] == Util.matches[countaux]) {
                                    encounter = aux;
                                    Util.showSuggestionsDate = false;
                                    break;
                                }
                                else {
                                    aux++;
                                }
                            }
                            if (countaux >= 4) {
                                break; 
                            }
                        }
                        countaux++;
                    }
                }
            }

            //Si la cedula es valida (obviamente ya que aqui la informacion no se puede modificar) permite agregar o cambiar una/la imagen 
            if (boxes[0].info.Length == 8) {

                if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), boxes[6].rect)) {
                    Util.copyPath = PathHelper.GetResourcePath(Path.Combine("Consultas", boxes[0].info + ".png"));
                    string imagePath = NativeFileDialog.GetFilePath();

                    if (imagePath != null) {
                        Console.WriteLine("Selected File: " + imagePath + "\n" + Util.copyPath);
                        File.Copy(imagePath, Util.copyPath, true);
                        boxes[6].info = Util.copyPath;
                        userImage = Raylib.LoadTexture(Util.copyPath);
                    }
                    else {
                        Console.WriteLine("No file selected.");
                    }
                }
            }

        CheckMenusCollision();
        }

        //Sub menu sobre Consultas proximas
        if (mode == 3) {
            CheckMenusCollision();
        }

        //Menu para agendar citas
        if (mode == 4) {
            CheckMenusCollision();
            canSave = true;

            //Cajas de informacion personal
            for (int i = 0; i < 7; i++) {
                boxes[i].DrawInfoName();
                boxes[i].Update();
                boxes[i].Draw();

                if(boxes[i].info == "") {
                    canSave = false;
                }

                if(boxes[i].name == "Cedula de identidad" && boxes[i].info.Length != 8) {
                    canSave = false;

                    //Hace todo lo relacionado con la sugerencias de cedula ya mencionado previamente en la primera aparicion de esta funcion (no lo hice una funcion porque hace alguna que otra cosa diferente en cada llamado)
                    if(boxes[i].clicked == true) {

                        List<String>cedulas = GetFiles.Archives;
                        Util.hasMatched = false;
                        Util.showSuggestions = true;
                        Util.matches.Clear();

                        foreach (string cedula in cedulas) {

                            if (cedula.Contains(boxes[0].info, StringComparison.OrdinalIgnoreCase) && boxes[i].info != "") {

                                foreach (string match in Util.matches) {

                                    if (cedula == match) {
                                        Util.hasMatched = true;
                                    }

                                }

                                if (Util.hasMatched == false) {
                                    string aux = cedula.Replace(".txt", "");
                                    Util.matches.Add(aux);
                                }                                 
                            }
                        }

                        int count = 0;
                        foreach (string match in Util.matches) {
                                Raylib.DrawRectangleRoundedLines(suggestionBoxes[count] = new Raylib_cs.Rectangle(Util.suggestions.X, Util.suggestions.Y + (count * 28), 221, 22), 0.5f, 2, black);
                                Raylib.DrawTextEx(Util.customFont, match, new Vector2(CenterInformation(match, (int)Util.suggestions.X, 221, 20), (Util.suggestions.Y + 2) + (count * 28)), 20, (float)1.0f, black);
                                count++;

                                if (count >= 4) {
                                    break;
                                }
                        
                        }
                        
                    }  

                    int countaux = 0;
                    if (Util.showSuggestions) {
                        foreach (Raylib_cs.Rectangle rect in suggestionBoxes) {
                            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), suggestionBoxes[countaux])) {
                                filePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".txt"));

                                string[] userInfo = File.ReadAllLines(filePath);

                                boxes[0]._wrappedLines[0] = boxes[0].info = userInfo[0];
                                boxes[1]._wrappedLines[0] = boxes[1].info = userInfo[1];
                                boxes[2]._wrappedLines[0] = boxes[2].info = userInfo[2];
                                boxes[3]._wrappedLines[0] = boxes[3].info = userInfo[3];
                                boxes[4]._wrappedLines[0] = boxes[4].info = userInfo[4];
                                boxes[5]._wrappedLines[0] = boxes[5].info = userInfo[5];
                                boxes[6].info = ".";

                                if (userInfo[6] != "") {
                                    string imagePath = PathHelper.GetResourcePath(Path.Combine("Consultas", Util.matches[countaux] + ".png"));
                                    userImage = Raylib.LoadTexture(imagePath);
                                }
                                
                                Util.showSuggestions = false;
                            }
                        countaux++;
                        }
                    }
                }

                if (boxes[0].info.Length == 8) {

                        if (boxes[i].name == "Foto" && Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), boxes[i].rect)) {
                            Util.copyPath = PathHelper.GetResourcePath(Path.Combine("Consultas", boxes[0].info + ".png"));
                            string imagePath = NativeFileDialog.GetFilePath();

                            if (imagePath != null) {
                                Console.WriteLine("Selected File: " + imagePath + "\n" + Util.copyPath);
                                File.Copy(imagePath, Util.copyPath, true);
                                boxes[i].info = Util.copyPath;
                                userImage = Raylib.LoadTexture(Util.copyPath);
                            }
                            else {
                                Console.WriteLine("No file selected.");
                            }
                        }
                    }


                if (boxes[i].name == "Foto" && boxes[i].info != "") {
                    Raylib.DrawTexturePro(userImage,new Raylib_cs.Rectangle(0, 0 , userImage.Width, userImage.Height), boxes[i].rect, Vector2.Zero, 0f, Raylib_cs.Color.White);
                }

            }

            //Cuadros de citas proximas
            foreach (TextBoxes upcoming in upcomingDateBoxes) {
                upcoming.Update();
                upcoming.DrawInfoName();
                upcoming.Draw();

                if (upcoming.info == "") {
                    canSave = false;
                }
            }

            if (canSave) {
                SaveInformation(1);
            }

        }

        //Muestra las citas programadAs
        if (mode == 5) {
            string[] upcoming = [];
            upcomingInformation.Clear();
            eraseRecs.Clear();
            int iteracion = 0;

            //Si existe si el archivo lo abre
            if (File.Exists(filePath)) {

                //Guarda cada una de las citas proximas
                upcoming = File.ReadAllText(filePath).Split("Encounter");

                for (int i = 1; i < upcoming.Length; i++) {
                    upcomingInformation.Add(upcoming[i].Split("\n"));
                }
                
                //No existen citas pendientes
                if (upcomingInformation.Count() == 0) {
                    Raylib.DrawTextEx(Util.customFont, "No hay citas pendientes!!", new Vector2(CenterInformation("No hay citas pendientes!!", 0, Raylib.GetScreenWidth(), 26), 130), 26, 1.0f, black);

                }

                //Si existe al menos una cita pendiente las muestra junto a la informacion correspondientE
                if (upcomingInformation.Count() > 0) {

                    Raylib_cs.Rectangle table = new Raylib_cs.Rectangle(200, 120, 880, 20 + (upcomingInformation.Count() - page > 10 ? 500 : (upcomingInformation.Count() - page) * 50));
                    Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(160, 60, 960, 100 + (upcomingInformation.Count() - page > 10 ? 510 : (upcomingInformation.Count() - page) * 51)), 0.5f, 2, black);
                    Raylib.DrawRectangleRoundedLines(table, 0.5f, 2, black);

                    Raylib.DrawTextEx(Util.customFont, "Listado de consultas proximas",
                                      new Vector2(CenterInformation("Listado de consultas proximas", 0, Raylib.GetScreenWidth(), 32), 70),
                                      32,
                                      1.0f,
                                      black);

                    Raylib.DrawTextEx(Util.customFont, "Fecha de la consulta", 
                                      new Vector2(273, 140),
                                      24,
                                      1.0f, 
                                      black);
                    Raylib.DrawTextEx(Util.customFont, "Turno", 
                                      new Vector2(587, 140),
                                      24, 
                                      1.0f,
                                      black);
                    Raylib.DrawTextEx(Util.customFont, "C.I",
                                      new Vector2(768, 140),
                                      24,
                                      1.0f,
                                      black);
                    Raylib.DrawTextEx(Util.customFont, "Nombre",
                                      new Vector2(913, 140),
                                      24, 
                                      1.0f, 
                                      black);

                    //Se encarga de poder navegar a tu antojo si existen mas de 10 citas (por paginas pero avanzas de una cita hacia la direccion que te permita moverte)
                    foreach (string[] array in upcomingInformation) {
                        
                        //Te ubica en la pagina que estas
                        if (iteracion < page) {
                            iteracion++;
                            continue;
                        }
                        //Guarda para luego comparar y poder borrar las citas pendientes si se desea
                        eraseRecs.Add(new Raylib_cs.Rectangle(282, 172 + (iteracion - page) * 45, 20,20));
                        //Imprime la informacion de esas cita por pantallA
                        Raylib.DrawTextEx(Util.customFont, array[1], new Vector2(CenterInformation(array[1], 273, 206, 20), 172 + ((iteracion - page) * 45)), 20, 1.0f, black);
                        Raylib.DrawTextEx(Util.customFont, array[2], new Vector2(CenterInformation(array[2], 587, 58, 20), 172 + ((iteracion - page) * 45)), 20, 1.0f, black);
                        Raylib.DrawTextEx(Util.customFont, array[3], new Vector2(CenterInformation(array[3], 769, 28, 20), 172 + ((iteracion - page) * 45)), 20, 1.0f, black);
                        Raylib.DrawTextEx(Util.customFont, array[4], new Vector2(CenterInformation(array[4], 913, 78, 20), 172 + ((iteracion - page)* 45)), 20, 1.0f, black);
                        iteracion++;

                        //evita mostrar mas de 10 citas por pantalla
                        if (iteracion >= page + 10) {
                            break;
                        }

                    }

                    //Imprime los rectangulos de borrary verifica si se quiere borrar alguna cita
                    int aux = 0;
                    foreach (Raylib_cs.Rectangle recs in eraseRecs) {
                        Raylib.DrawTexturePro(Util.erase, new Raylib_cs.Rectangle(0, 0, 13, 13), recs, Vector2.Zero, 0f, Raylib_cs.Color.White);

                        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), recs)) {
                            string auxString = "";
                            
                            for (int i = 0; i < upcomingInformation.Count(); i++) {

                                if (i != page+aux) {
                                    auxString = auxString  + "Encounter" + upcoming[i + 1];
                                }
                                
                            }
                            File.WriteAllText(filePath, auxString);
                        }
                        aux++;
                    }
                }

                //Si estamos en la mitad de la navegacion nos permite mover a cualquier lado (una antes o una despues)
                if (page > 0 && page < upcomingInformation.Count() -1) {
                    Raylib_cs.Rectangle lastPage = new Raylib_cs.Rectangle(100, 100, 40, 40);
                    Raylib_cs.Rectangle nextPage = new Raylib_cs.Rectangle(100, 200, 40, 40);

                    if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), lastPage)) {
                        page--;

                    }
                    if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), nextPage)) {
                        page++;
                    }

                    Raylib.DrawTexturePro(Util.up, new Raylib_cs.Rectangle(0, 0, 11, 13), lastPage, Vector2.Zero, 0, Raylib_cs.Color.White);
                    Raylib.DrawTexturePro(Util.down, new Raylib_cs.Rectangle(0, 0, 11, 13), nextPage, Vector2.Zero, 0, Raylib_cs.Color.White);
                }

                //Estamos al comienzo (solo podemos bajar)
                if (page <= 0 && upcomingInformation.Count() > 1) {
                    Raylib_cs.Rectangle nextPage = new Raylib_cs.Rectangle(100, 200, 40, 40);
                    
                    if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), nextPage)) {
                        page++;
                    }
                    Raylib.DrawTexturePro(Util.down, new Raylib_cs.Rectangle(0, 0, 11, 13), nextPage, Vector2.Zero, 0, Raylib_cs.Color.White);
                }

                //Estamos al final (solo podemos subir)
                if (page == upcomingInformation.Count() - 1 && upcomingInformation.Count() > 1) {
                    Raylib_cs.Rectangle lastPage = new Raylib_cs.Rectangle(100, 100, 40, 40);
                    
                    if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), lastPage)) {
                        page--;
                    }
                    Raylib.DrawTexturePro(Util.up, new Raylib_cs.Rectangle(0, 0, 11, 13), lastPage, Vector2.Zero, 0, Raylib_cs.Color.White);        
                }

            } else {
               Console.WriteLine("Llameme porfavor");
            }

            CheckMenusCollision();
        }
        Raylib.EndDrawing();
        }
    //Cierra la ventanA
    Raylib.CloseWindow();
    }

    //Dibuja todos los titulos de los cuadros (Nombre, Apellido, Foto, etc...)
    public static void DrawTitles() {

        Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(20, 20, 1240, 250), 0.5f, 2, black);
        Raylib.DrawTextEx(Util.customFont,
                          "Datos del paciente",
                          new Vector2(CenterInformation("Datos del paciente", 20, 1240, 32), 30),
                          32,
                          (float)1.0f,
                          black);

        Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(20, 300, 975, 395), 0.5f, 2, black);
        Raylib.DrawTextEx(Util.customFont,
                          "Datos de la consulta",
                          new Vector2(CenterInformation("Datos de la consulta", 20, 975, 32), 310),
                          32,
                          (float)1.0f,
                          black);


        //Imprime la fecha y hora en el momentO
        DateTime now = DateTime.Now;
        Raylib.DrawTextEx(Util.customFont, date, new Vector2(372, 345), 32, (float)1.0f, black);
        Raylib.DrawTextEx(Util.customFont, time, new Vector2(529, 345), 32, (float)1.0f, black);
        
    }

    //Ayuda a organizar todo relativo a un cuadrado o a lo que se desea (la use para todo el texto)
    public static int CenterInformation(string info, int X, int width, int size) {

        int textWidth = (int)Raylib.MeasureTextEx(Util.customFont, info, size, (float)1.0f).X;
        int textX = X + (width - textWidth) / 2;
        return textX;

    }

    //Funcion encargada de imprimir texto indicativo de donde se encuentre y maneja el boton de regresar (es decir, la navegacion del programa en su totalidad)
    public static void CheckMenusCollision() {
        //Los mode son los mismos de la funcion main
        if (mode == -1) {

            if (Raylib.IsMouseButtonPressed(MouseButton.Left)) {
        
                if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), menuBoxes[0])) {mode = 0;}
                if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), menuBoxes[1])) {mode = 1;}
                if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), menuBoxes[2])) {mode = 3;}
                
            } 
        }
    
        if (mode == 0) {
            Raylib.DrawRectangleRoundedLines(cleanUser, 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Limpiar",
                                new Vector2(CenterInformation("Limpiar", (int)cleanUser.X, 110, 22), 40),
                                22,
                                (float)1.0f, 
                                black);
            Raylib.DrawRectangleRoundedLines(cleanConsulta, 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Limpiar",
                                new Vector2(CenterInformation("Limpiar", (int)cleanConsulta.X, 110, 22), 373),
                                22,
                                (float)1.0f, 
                                black);
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), cleanUser)) {
                boxes[0]._wrappedLines[0] = boxes[0].info = "";
                boxes[1]._wrappedLines[0] = boxes[1].info = "";
                boxes[2]._wrappedLines[0] = boxes[2].info = "";
                boxes[3]._wrappedLines[0] = boxes[3].info = "";
                boxes[4]._wrappedLines[0] = boxes[4].info = "";
                boxes[5]._wrappedLines[0] = boxes[5].info = "";
                boxes[6].info = "";
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), cleanConsulta)) {
                boxes[7]._wrappedLines.Clear();
                boxes[7]._wrappedLines.Add("");
                boxes[7].info = "";
                boxes[8]._wrappedLines.Clear();
                boxes[8]._wrappedLines.Add("");
                boxes[8].info = "";
                boxes[9]._wrappedLines.Clear();
                boxes[9]._wrappedLines.Add("");
                boxes[9].info = "";
            }

            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(1040, 470, 195, 40), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", 1040, 195, 32), 475), 32, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = - 1;
            }
        }

        if (mode == 1) {

            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(Raylib.GetScreenWidth()/2 - 195/2, 660, 195, 40), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", (int)home.X, 195, 32), 662), 32, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = - 1;
            }
        }

        if (mode == 2) {

            Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(20, 20, 1240, 250), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont,
                             "Datos del paciente",
                             new Vector2(CenterInformation("Datos del paciente", 20, 1240, 32), 30),
                             32,
                             (float)1.0f,
                             black);

            Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(20, 285, 1240, 420), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont,
                             "Consultas previas",
                             new Vector2(CenterInformation("Consultas previas", 20, 1240, 32), 294),
                             32,
                             (float)1.0f,
                             black);

            Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(100, 400, 1080, 300), 0.5f, 2, black);
            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(73, 35, 195, 30), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", (int)home.X, 195, 28), 37), 28, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = 1;
            }
        }

        if (mode == 3) {

            Raylib.DrawRectangleRoundedLines(upcomingDates[0], 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Agendar consulta", new Vector2(CenterInformation("Agendar consulta", (int)upcomingDates[0].X, (int)upcomingDates[0].Width, 36), upcomingDates[0].Y + 22), 36, 1.0f, black);
            Raylib.DrawRectangleRoundedLines(upcomingDates[1], 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Revisar agenda", new Vector2(CenterInformation("Revisar agenda",  (int)upcomingDates[1].X, (int)upcomingDates[1].Width, 36), upcomingDates[1].Y + 22), 36, 1.0f, black);
            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(upcomingDates[0].X, 435, 300, 45), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", (int)home.X, 300, 30), 442), 30, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = -1;
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), upcomingDates[0])) {
                mode = 4;
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), upcomingDates[1])) {
                filePath = PathHelper.GetResourcePath(Path.Combine("Consultas pendientes", "Consultas pendientes.txt"));
                mode = 5;
            }  
        }
 
        if (mode == 4) {

            Raylib.DrawRectangleRoundedLines(new Raylib_cs.Rectangle(20, 20, 1240, 250), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont,
                          "Datos del paciente",
                          new Vector2(CenterInformation("Datos del paciente", 20, 1240, 32), 30),
                          32,
                          (float)1.0f,
                          black);
                          Raylib.DrawRectangleRoundedLines(cleanUser, 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Limpiar",
                                new Vector2(CenterInformation("Limpiar", (int)cleanUser.X, 110, 22), 40),
                                22,
                                (float)1.0f, 
                                black);
                                
            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), cleanUser)) {
                boxes[0]._wrappedLines[0] = boxes[0].info = "";
                boxes[1]._wrappedLines[0] = boxes[1].info = "";
                boxes[2]._wrappedLines[0] = boxes[2].info = "";
                boxes[3]._wrappedLines[0] = boxes[3].info = "";
                boxes[4]._wrappedLines[0] = boxes[4].info = "";
                boxes[5]._wrappedLines[0] = boxes[5].info = "";
                boxes[6].info = "";
            }
            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(Raylib.GetScreenWidth()/2 - 195/2, 660, 195, 40), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", (int)home.X, 195, 32), 662), 32, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = 3;
            }
        }

        if (mode == 5) {

            Raylib.DrawRectangleRoundedLines(home = new Raylib_cs.Rectangle(10, 20, 155, 40), 0.5f, 2, black);
            Raylib.DrawTextEx(Util.customFont, "Regresar", new Vector2(CenterInformation("Regresar", (int)home.X, 155, 32), 22), 32, 1.0f, black);

            if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), home)) {
                mode = 3;
            }
        }

    }

    //Se encarga de guardar informacion segun lo requerido (el entero se encarga de indicar que tipo de guardado es)
    public static void SaveInformation(int mode) {
        string consulta = "";
        string registro = "";

        //boton de guardado
        Raylib_cs.Rectangle Save = new Raylib_cs.Rectangle(mode == 0 ? 400 : 530,
                                                           mode == 0 ? 655 : 535,
                                                           220,
                                                           30);

        Raylib.DrawRectangleRoundedLines(Save, 0.5f, 2, black);
        Raylib.DrawTextEx(Util.customFont,
                          "Guardar consulta",
                          new Vector2(CenterInformation("Guardar consulta", (int)Save.X, 220, 20), Save.Y + 4),
                          20,   
                          (float)1.0f,
                          black);

        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Save)) {

            if (mode == 0) {
                consultasPath = PathHelper.GetResourcePath(Path.Combine("Consultas", boxes[0].info + ".txt"));
                consulta = "Encounter\n" + date + 
                                    "\n" + time + 
                                    "\n" + boxes[7].info +
                                    "\n" + boxes[8].info +
                                    "\n" + boxes[9].info ;
            }

            if (mode == 1) {
                consultasPath = PathHelper.GetResourcePath(Path.Combine("Consultas pendientes", "Consultas pendientes.txt"));
                string [] aux = boxes[1].info.Split(" ");
                string [] aux2 = boxes[2].info.Split(" ");
                string name = aux[0] + " " + aux2[0];

                consulta = "Encounter\n" + upcomingDateBoxes[0].info +
                                    "\n" + upcomingDateBoxes[1].info +
                                    "\n" + boxes[0].info +
                                    "\n" + name;
            }

            registro = boxes[0].info + "\n" +
                              boxes[1].info + "\n" +
                              boxes[2].info + "\n" +
                              boxes[3].info + "\n" +
                              boxes[4].info + "\n" +
                              boxes[5].info + "\n" +
                              boxes[6].info;

            if (!File.Exists(consultasPath)) {
                if (mode == 0) {
                    File.WriteAllText(consultasPath, registro);
                    File.AppendAllText(consultasPath, consulta);
                }
                if (mode == 1) {
                    File.AppendAllText(consultasPath, consulta);
                }
                
            } else {
                File.AppendAllText(consultasPath, consulta);
            }
        }

    }

    public static void UpdateInformationBoxes(string[] information) {
        boxes[0]._wrappedLines[0] = boxes[0].info = information[0];
        boxes[1]._wrappedLines[0] = boxes[1].info = information[1];
        boxes[2]._wrappedLines[0] = boxes[2].info = information[2];
        boxes[3]._wrappedLines[0] = boxes[3].info = information[3];
        boxes[4]._wrappedLines[0] = boxes[4].info = information[4];
        boxes[5]._wrappedLines[0] = boxes[5].info = information[5];
        boxes[6].info = "."; 

        encounter = userInformation.Count() - 1;
        registerBoxes[1]._wrappedLines[0] = userInformation[encounter][3];
        registerBoxes[2]._wrappedLines[0] = userInformation[encounter][4];
        registerBoxes[3]._wrappedLines[0] = userInformation[encounter][5];   
    }

}