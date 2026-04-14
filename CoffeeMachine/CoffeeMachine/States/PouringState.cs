namespace CoffeeMachine.States;

/// <summary>
/// Stav: Nalévá se horká voda.
/// Tlačítko je NEAKTIVNÍ — přerušení by mohlo způsobit úraz.
/// </summary>
public class PouringState : ICoffeeMachineState
{
    public string DisplayName => "Nalévání horké vody";

    public void OnButtonPress(CoffeeMachineContext machine)
    {
        Console.WriteLine("\n! Tlačítko je nyní neaktivní — probíhá nalévání horké vody.");
        Console.WriteLine("  Počkejte prosím na dokončení procesu.");
    }

    /// <summary>
    /// Simuluje dokončení nalévání.
    /// V reálném kávovaru by tuto metodu volal hardware (senzor hladiny / timer).
    /// </summary>
    public void PouringComplete(CoffeeMachineContext machine)
    {
        Console.WriteLine($"\n✓ {machine.SelectedDrink} je připraveno. Dobrou chuť!");
        machine.SelectedDrink = null;
        machine.TransitionTo(new WaitingState());
    }
}
