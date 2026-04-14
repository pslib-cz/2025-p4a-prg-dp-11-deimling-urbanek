namespace CoffeeMachine.States;

/// <summary>
/// Stav: Kávovar čeká na výběr nápoje.
/// Stisk tlačítka zobrazí nabídku nápojů a přejde do mletí.
/// </summary>
public class WaitingState : ICoffeeMachineState
{
    public string DisplayName => "Čekání na výběr nápoje";

    public void OnButtonPress(CoffeeMachineContext machine)
    {
        Console.WriteLine("\n=== NABÍDKA NÁPOJŮ ===");
        Console.WriteLine("1) Espresso");
        Console.WriteLine("2) Cappuccino");
        Console.WriteLine("3) Americano");
        Console.Write("Vyberte nápoj (1-3): ");

        var choice = Console.ReadLine();
        string selected = choice switch
        {
            "1" => "Espresso",
            "2" => "Cappuccino",
            "3" => "Americano",
            _   => null!
        };

        if (selected is null)
        {
            Console.WriteLine("Neplatná volba. Zkuste to znovu.");
            return;
        }

        Console.WriteLine($"\n> Vybráno: {selected}. Spouštím mletí kávy...");
        machine.SelectedDrink = selected;
        machine.TransitionTo(new GrindingState());
    }
}
