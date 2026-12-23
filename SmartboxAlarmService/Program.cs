using Microsoft.Extensions.Configuration;
using SmartboxAlarmService.Model;
using SmartboxAlarmService.Services;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security;
using System.Text;
using System.Text.Json;
using SmartboxAlarmService;
//using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = new ConfigurationBuilder();

        IConfiguration configuration = builder.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var SmartboxService = new SmartboxService(configuration);
        var EmailService = new EmailService(configuration);

        List<EventMessageType> MessageTypes = await SmartboxService.GetEventMessageTypes();
        List<EventMessage> Messages = await SmartboxService.GetEventMessages();

        while (true)
        {
            try
            {
                Messages = await SmartboxService.GetEventMessages();

                EventMessage LastMessage = Messages.Where(M => (M.EmailSended == "0" && M.DontSend == "0")).FirstOrDefault();

                if (LastMessage is not null)
                { 
                    var Unidades = await SmartboxService.GetUnidades();
                    var unidad = Unidades.Where(u => u.Id == LastMessage.Id_unidad).FirstOrDefault();

                    var cuarteles = await SmartboxService.GetCuarteles();
                    var cuartel = cuarteles.Where(c => c.Id_unidad == unidad.Id).FirstOrDefault();

                    var eventType = MessageTypes.Where(t => t.Id == LastMessage.Id_MessageType).FirstOrDefault();

                    await EmailService.SendEmail(eventType.Name + " En " + (cuartel is not null ? cuartel.Name : "sin cuartel"), "MessageData :" + LastMessage.MessageText);

                    if ( await SmartboxService.SetEventMessageToEmailSended(LastMessage) )
                    {
                        Console.WriteLine($"Correo enviado eventMessage_Id = "+ LastMessage.Id);
                    }

                }
                else {
                    Console.WriteLine($"Sin mensajes Disponibles para enviar");
                }


                await Task.Delay(5000);

                //REGISTRAR la actividad de la App en SMARTBOX   
                SmartboxService.NotifyActivity();
                Console.WriteLine("un ciclo completado");

            }
            catch (Exception e) {
                Console.WriteLine(e.Message);
            }

        }
    }
}
