//Observer del tutorial:
//- Los Observables son los TutorialStep: cada paso notifica con NotifyObservers.
//- El Observer es el TutorialManager: se suscribe solo al paso que esta corriendo.
//Quien dispara cada evento:
//  StepCompleted -> lo invoca el TutorialStep en Complete (cuando se cumple su condicion),
//                   y reacciona el TutorialManager pasando al siguiente paso.
public enum TutorialEvent
{
    StepCompleted   //el paso termino -> solo reacciona TutorialManager
}
