using ControleDeFuncionarios.Controllers;

var funcionariocontroller = new FuncionarioController();
funcionariocontroller.CadastrarFuncionario();

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();