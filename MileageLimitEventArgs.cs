using System;

// Цей клас несе інформацію про подію (повідомлення, поточний пробіг, час)
public class MileageLimitEventArgs : EventArgs
{
    public string Message { get; }
    public double CurrentMileage { get; }
    public DateTime TimeOfEvent { get; }

    public MileageLimitEventArgs(string message, double currentMileage)
    {
        Message = message;
        CurrentMileage = currentMileage;
        TimeOfEvent = DateTime.Now;
    }
}