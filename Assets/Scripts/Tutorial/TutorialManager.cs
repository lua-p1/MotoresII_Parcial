using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Ejecuta los pasos del tutorial en orden, uno por uno.
//Cada step, al terminar, llama a Complete() -> notifica StepCompleted -> lo recibo en Notify y paso al siguiente step.
public class TutorialManager : MonoBehaviour, IObserver<TutorialEvent>
{
    [SerializeField] private List<TutorialStep> steps = new List<TutorialStep>();
    private Dictionary<TutorialEvent, Action> _actions;
    private int _currentIndex = -1;
    private TutorialStep _currentStep;
    private void Awake()
    {
        _actions = new Dictionary<TutorialEvent, Action>();
        FillDictionary();
    }
    private void FillDictionary()
    {
        _actions.Add(TutorialEvent.StepCompleted, NextStep);
    }
    //Espero un frame: el ScreenManager pushea la pantalla base (ScreenGameplay) en su Start.
    //Si pusheo la hint antes, la base queda arriba de ella y la desactiva.
    private IEnumerator Start()
    {
        yield return null;
        NextStep();
    }
    //Me desuscribo del step actual, avanzo _currentIndex, me suscribo al siguiente y le hago Begin().
    //Si no hay mas steps, _currentStep queda en null y el tutorial termino.
    private void NextStep()
    {
        if (_currentStep != null)
            _currentStep.Unsubscribe(this);
        _currentIndex++;
        if (_currentIndex >= steps.Count)
        {
            _currentStep = null;
            return;
        }
        _currentStep = steps[_currentIndex];
        _currentStep.Subscribe(this);
        _currentStep.Begin();
    }
    //Lo llama el step actual (Observer): busco la accion del evento en el diccionario (FillDictionary) y la ejecuto -> StepCompleted = NextStep
    public void Notify(TutorialEvent action)
    {
        if (_actions.ContainsKey(action))
            _actions[action].Invoke();
    }
    //Si se destruye el manager (cambio de escena) con un step en curso, me desuscribo
    private void OnDestroy()
    {
        if (_currentStep != null)
            _currentStep.Unsubscribe(this);
    }
}
