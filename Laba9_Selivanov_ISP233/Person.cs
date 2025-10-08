using MyClass;
using Newtonsoft.Json;
using HtmlAgilityPack;

namespace Laba9_Selivanov_ISP233
{
    internal class Person
    {
        public delegate void MessageHandler(string text);
        public delegate void NumberHandler(int number);
        public delegate void TemperatureEventHandler(string message);
        public delegate void MotionEventHandler(string message);
        static void Main(string[] args) {
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            var smartLight = new SmartLight();

            tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += smartLight.TurnOn;

            Console.WriteLine("=== Симуляция умного дома ===");

            motionSensor.DetectMotion(true);
            smartLight.TurnOn("Обнаружение движение");
            Thread.Sleep(3000);
            smartLight.TurnOff();


            /*Player player = new();
            player.OnDeath += PlayerDie;
            player.OnDeath += ShowGame;
            player.TakeDamage(100);*/


            /*MessageHandler handler = ShowMessage;
            handler("chernopopiu");
            NumberHandler handler2 = Double;
            handler2 += Square;
            handler2(15);*/

            /*int? number = null;
            Console.WriteLine(number);
            number = 10;
            Console.WriteLine(number);*/
            /*Console.WriteLine(name?.Length);
            string? name2 = null;
            string res = name ?? "Default";
            Console.WriteLine(res);*/

            /*Console.WriteLine("Введи url по бырому:");
            string? url = Console.ReadLine();
            if(!string.IsNullOrWhiteSpace(url)) {
                try {
                    HttpClient client = new();
                    string html = await client.GetStringAsync(url);
                    HtmlDocument doc = new();
                    doc.LoadHtml(html);
                    var titleNode = doc.DocumentNode.SelectSingleNode("//title");
                    if(titleNode != null) {
                        Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
                    }
                    else {
                        Console.WriteLine($"Заголовок страницы не найден");
                    }
                }catch(Exception ex){ Console.WriteLine(ex.Message); }
            }
            else {
                Console.WriteLine("Url отсутствует как и твой мозг");
            }*/

            /*Person2 negger = new("Chernish");
            Fruit lisiu = new() { Name = "Apelsin", Quantity = 5 };
            string json = JsonConvert.SerializeObject(lisiu);
            Console.WriteLine($"JSON: {json}");
            var debil = JsonConvert.DeserializeObject < Fruit > (json);
            Console.WriteLine($"{debil.Name}, {debil.Quantity}");*/
        }
        public class SmartLight {
            private bool isOn = false;
            public void TurnOn(string message) {
                if (!isOn) {
                    isOn = true;
                    Console.WriteLine("[Лампочка]! Включена (триггер: движение)");
                }
            }
            public void TurnOff() {
                if (isOn) {
                    isOn = false;
                    Console.WriteLine("[Лампочка]! Выключена (прошло время без движения)");
                }
            }
        }


        public class TemperatureSensor 
        {
            public event TemperatureEventHandler OnOverheat;
            public void CheckTemperature(int currentTemp) {
                if(currentTemp > 30) {
                    OnOverheat?.Invoke($"!! Температура критическая: {currentTemp}°C!");
                }
            }
        }

        public class MotionSensor {
            public event MotionEventHandler OnMotionDetected;
            public void DetectMotion(bool isMotion) {
                if (isMotion) {
                    OnMotionDetected?.Invoke("!!! Обнаружено движение в коридоре!");
                }
            }
        }

        public class Notifier {
            public static void SendTemperatureAlert(string message) {
                Console.WriteLine($"[Уведомление] {message}");
            }
            public static void LogMotionEvent(string message) {
                Console.WriteLine($"[Лог] {message} (время: {DateTime.Now})");
            }
        }


        static void PlayerDie() {
            Console.WriteLine("Враги вин ты ло*");
        }
        static void ShowGame() {
            Console.WriteLine("GAME OVER!!! lol kek chebyrek");
        }
        static void Double(int num) {
            Console.WriteLine($"X2: {num*2}");
        }
        static void Square(int num) {
            Console.WriteLine($"Kvadrat: {num*num}");
        }
        static void ShowMessage(string message) {
            Console.WriteLine($"Message: {message}");
        }
    }
    public class Fruit {
        public string Name { get; set; }
        public int Quantity { get; set; }

    }
}
