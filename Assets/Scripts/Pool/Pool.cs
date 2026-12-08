using System;
using System.Collections.Generic;
//Object Pool generico: en vez de Instantiate/Destroy todo el tiempo, reutiliza objetos apagados.
//Al crearse fabrica initSize objetos y los apaga. GetObject saca uno (o crea otro si no quedan) y lo prende;
//ReturnObject lo apaga y lo guarda para la proxima. Como crear, prender y apagar se lo pasan por parametro.
public class Pool<T>
{
    private Func<T> _factoryMethod;
    private Action<T> _turnOnCallBack;
    private Action<T> _turnOffCallBack;
    private Stack<T> _currentStack;
    public Pool(Func<T> factoryMethod, Action<T> turnOnCallBack, Action<T> turnOffCallBack, int initSize)
    {
        _currentStack = new Stack<T>();
        _factoryMethod = factoryMethod;
        _turnOnCallBack = turnOnCallBack;
        _turnOffCallBack = turnOffCallBack;
        for (int i = 0; i < initSize; i++)
        {
            T obj = _factoryMethod();
            _turnOffCallBack(obj);
            _currentStack.Push(obj);
        }
    }
    public T GetObject()
    {
        T result = default(T);
        if (_currentStack.Count == 0)
        {
            result = _factoryMethod();
        }
        else
        {
            result = _currentStack.Pop();
        }
        _turnOnCallBack(result);
        return result;
    }
    public void ReturnObject(T obj)
    {
        _turnOffCallBack(obj);
        _currentStack.Push(obj);
    }
}
