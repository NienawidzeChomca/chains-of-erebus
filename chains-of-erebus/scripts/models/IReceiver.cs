using Godot;
using System;
using System.Threading.Tasks;

// Main purpose of this interface is for emitter nodes (levers etc.) to use Receive() method in foreach easily
public interface IReceiver
{
    Task Receive(bool value);
}