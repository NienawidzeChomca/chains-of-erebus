using Godot;
using System;
using System.Threading.Tasks;

public interface IReceiver
{
    Task ReceiveSignal(bool value);
}