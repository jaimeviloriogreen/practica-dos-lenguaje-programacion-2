using Spectre.Console;

string userName = AnsiConsole.Ask<string>("What's your [green]name[/]?");
int userAge = AnsiConsole.Ask<int>("How old are you?");
decimal userSalary = AnsiConsole.Ask<decimal>("Give me your salary: ");

bool continueUser = AnsiConsole.Confirm("Continue with installation?");

if (userAge > 16) {
  Console.WriteLine(userSalary.GetType().Name);
  AnsiConsole.MarkupLine($"Hello, [blue]{userName}[/]!");
  AnsiConsole.MarkupLine($"I'm, [blue]{userAge}[/] years old!");
}
else {
  AnsiConsole.MarkupLine("[red]Cancell operation![/]");
}

var table = new Table();

string[] encabezados = ["Nombre", "Apellido", "Nota"];
Array.ForEach(encabezados, (e) => table.AddColumn(e));

List<(string Nombre, string Apellido, int Nota)> estudiantes = [
  ("Juan", "Rosario", 78),
  ("Pedro", "Quezada", 65),
  ("María", "Pérez", 87),
  ("Alfredo", "Méndez", 70)
];

estudiantes.ForEach((est) => {
  // .AddRow() espera strings como parámetros
  table.AddRow(est.Nombre, est.Apellido, est.Nota.ToString());
});

AnsiConsole.Write(table);