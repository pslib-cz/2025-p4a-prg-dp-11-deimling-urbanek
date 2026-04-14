namespace CoffeeMachine.States;

/// <summary>
/// Stav: Kávovar meleje kávu.
/// Stisk tlačítka proces okamžitě zruší a vrátí kávovar do čekání.
/// </summary>
public class GrindingState : ICoffeeMachineState
{
    public string DisplayName => "Mletí kávy";

    public void OnButtonPress(CoffeeMachineContext machine)
    {
        Console.WriteLine("\n> ZRUŠENO: Mletí kávy bylo přerušeno uživatelem.");
        machine.SelectedDrink = null;
        machine.TransitionTo(new WaitingState());
    }

    /// <summary>
    /// Simuluje dokončení mletí a automatický přechod na nalévání.
    /// V reálném kávovaru by tuto metodu volal hardware (timer / senzor).
    /// </summary>
    public void GrindingComplete(CoffeeMachineContext machine)
    {
        Console.WriteLine("> Mletí dokončeno. Spouštím nalévání horké vody...");
        machine.TransitionTo(new PouringState());
    }
}
