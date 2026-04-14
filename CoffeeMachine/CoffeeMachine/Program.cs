using CoffeeMachine;
using CoffeeMachine.States;

// ─────────────────────────────────────────────
//  Demonstrace návrhového vzoru State
//  Scénáře:
//   A) Normální průběh: výběr → mletí → nalévání → hotovo
//   B) Zrušení během mletí stiskem tlačítka
//   C) Pokus o stisk tlačítka při nalévání (blokováno)
// ─────────────────────────────────────────────

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("╔══════════════════════════════════════╗");
Console.WriteLine("║        SIMULACE KÁVOVARU             ║");
Console.WriteLine("║     Návrhový vzor: State             ║");
Console.WriteLine("╚══════════════════════════════════════╝\n");

RunMenu();

static void RunMenu()
{
    while (true)
    {
        Console.WriteLine("\nVyberte scénář:");
        Console.WriteLine("  1) Normální průběh přípravy kávy");
        Console.WriteLine("  2) Zrušení během mletí");
        Console.WriteLine("  3) Pokus o stisk tlačítka při nalévání");
        Console.WriteLine("  0) Konec");
        Console.Write("\nVolba: ");

        switch (Console.ReadLine())
        {
            case "1": ScenarioNormalFlow();          break;
            case "2": ScenarioCancelGrinding();      break;
            case "3": ScenarioButtonDuringPouring(); break;
            case "0": Console.WriteLine("Kávovar vypnut."); return;
            default:  Console.WriteLine("Neplatná volba."); break;
        }
    }
}

// ── Scénář A: celý normální průběh ──────────────────────────────────────────
static void ScenarioNormalFlow()
{
    Console.WriteLine("\n── Scénář A: Normální průběh ──");

    var machine = new CoffeeMachineContext(new WaitingState());

    // Uživatel stiskne tlačítko → zobrazí se nabídka, vybere nápoj → přejde do GrindingState
    machine.PressButton();

    // Simulace: hardware oznamuje "mletí dokončeno"
    if (machine.GetCurrentState() is GrindingState grinding)
    {
        SimulatePause("Mletí probíhá");
        grinding.GrindingComplete(machine);
    }

    // Simulace: hardware oznamuje "nalévání dokončeno"
    if (machine.GetCurrentState() is PouringState pouring)
    {
        SimulatePause("Nalévání probíhá");
        pouring.PouringComplete(machine);
    }
}

// ── Scénář B: zrušení stiskem tlačítka při mletí ────────────────────────────
static void ScenarioCancelGrinding()
{
    Console.WriteLine("\n── Scénář B: Zrušení během mletí ──");

    var machine = new CoffeeMachineContext(new WaitingState());
    machine.PressButton();   // výběr nápoje → přechod do GrindingState

    if (machine.GetCurrentState() is GrindingState)
    {
        Console.WriteLine("\n[Demo] Uživatel stiskne tlačítko během mletí:");
        machine.PressButton();  // → GrindingState.OnButtonPress zruší a vrátí do WaitingState
    }
}

// ── Scénář C: neaktivní tlačítko při nalévání ───────────────────────────────
static void ScenarioButtonDuringPouring()
{
    Console.WriteLine("\n── Scénář C: Stisk tlačítka při nalévání ──");

    var machine = new CoffeeMachineContext(new WaitingState());
    machine.PressButton();   // výběr nápoje → GrindingState

    if (machine.GetCurrentState() is GrindingState grinding)
    {
        grinding.GrindingComplete(machine);   // přeskočíme přímo na PouringState
    }

    Console.WriteLine("\n[Demo] Uživatel se pokusí stisknout tlačítko při nalévání:");
    machine.PressButton();  // → PouringState.OnButtonPress vypíše varování, nic nezruší

    // Nalévání dokončí hardware normálně
    if (machine.GetCurrentState() is PouringState pouring)
    {
        pouring.PouringComplete(machine);
    }
}

static void SimulatePause(string message)
{
    Console.Write($"\n[Hardware] {message}");
    for (int i = 0; i < 3; i++) { Thread.Sleep(400); Console.Write("."); }
    Console.WriteLine();
}
