using System;

public delegate void NotifyCustomer(string message);
public class Order
{
    public string OrderId { get; set; }
    public void UpdateStatus(string newStatus, NotifyCustomer notify)
    {
        Console.WriteLine($"Статус заказа {OrderId} обновлен: {newStatus}");
        notify(newStatus);
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Order myOrder = new Order();
        myOrder.OrderId = "12345";

        NotifyCustomer customerNotification;
        customerNotification = null;

        customerNotification += SendEmail;
        customerNotification += SendSms;
        customerNotification += SendPushNotification;

        myOrder.UpdateStatus("Оформлен", customerNotification);
        myOrder.UpdateStatus("Оплачен", customerNotification);
        myOrder.UpdateStatus("Отправлен", customerNotification);

        customerNotification -= SendEmail;
        myOrder.UpdateStatus("Доставлен", customerNotification);

    }
    public static void SendEmail(string message)
    {
        Console.WriteLine("Email отправлен: {0}", message);
    }
    public static void SendSms(string message)
    {
        Console.WriteLine("SMS отправлено: {0}", message);
    }
    public static void SendPushNotification(string message)
    {
        Console.WriteLine("Push-уведомление: {0}", message);
    }
}
