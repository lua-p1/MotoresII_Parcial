using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Ejecuta los pasos del tutorial en orden, uno por uno.
//Los pasos se cargan por Inspector: el orden de la lista es el orden del tutorial.
//Es Observer de los pasos (como el EnemyBase con el Model): se suscribe solo al paso que esta corriendo
//y cuando ese paso avisa StepCompleted pasa al siguiente. No conoce ningun paso concreto.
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
    //Recibe todos los eventos del paso, pero solo reacciona a los que estan en el diccionario
    private void FillDictionary()
    {
        _actions.Add(TutorialEvent.StepCompleted, NextStep);
    }
    //Espero un frame: el ScreenManager pushea la pantalla base en su Start
    private IEnumerator Start()
    {
        yield return null;
        NextStep();
    }
    //Me desuscribo del paso que termino, me suscribo al siguiente y lo arranco
    private void NextStep()
    {
        if (_currentStep != null)
            _currentStep.Unsubscribe(this);
        _currentIndex++;
        if (_currentIndex >= steps.Count)
        {
            _currentStep = null;
            return; //termino el tutorial
        }
        _currentStep = steps[_currentIndex];
        _currentStep.Subscribe(this);
        _currentStep.Begin();
    }
    public void Notify(TutorialEvent action)
    {
        if (_actions.ContainsKey(action))
            _actions[action].Invoke();
    }
    private void OnDestroy()
    {
        if (_currentStep != null)
            _currentStep.Unsubscribe(this);
    }
}
