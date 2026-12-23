using Microsoft.Extensions.Configuration;
using SmartboxAlarmService.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SmartboxAlarmService.Services
{
    class SmartboxService
    {
        public SmartboxService( IConfiguration configuration)
        {
            this.sharedClient = new HttpClient();
            this.sharedClient.BaseAddress = new Uri(configuration.GetSection("ApiSettings:BaseAddress").Value);
            this.PostDataAddress = configuration.GetSection("ApiSettings:PostDataAddress").Value;
            this.PostDataKey = configuration.GetSection("ApiSettings:PostDataKey").Value;
            this.ActivityMonitorAddress = configuration.GetSection("ApiSettings:ActivityMonitorAddress").Value;
            this.ActivityMonitorKey = configuration.GetSection("ApiSettings:ActivityMonitorKey").Value;
            this.AppName = configuration.GetSection("AppSettings:AppName").Value;
            this.GetCuartelesUri = configuration.GetSection("ApiSettings:GetCuartelesUri").Value;
            this.GetUnidadesUri = configuration.GetSection("ApiSettings:GetUnidadesUri").Value;
            this.GetEventMessagesUri = configuration.GetSection("ApiSettings:GetEventMessagesUri").Value;
            this.GetEventMessageTypesUri = configuration.GetSection("ApiSettings:GetEventMessageTypesUri").Value;
            this.UpdateEventMessageUri = configuration.GetSection("ApiSettings:UpdateEventMessageUri").Value;
        }

        private HttpClient sharedClient;
        private string PostDataAddress;
        private string PostDataKey;
        private string ActivityMonitorAddress;
        private string ActivityMonitorKey;
        private string AppName;

        private string GetEventMessagesUri;
        private string GetEventMessageTypesUri;
        private string GetUnidadesUri;
        private string GetCuartelesUri;
        private string UpdateEventMessageUri;

        async public Task<List<EventMessageType>> GetEventMessageTypes()
        {
            var response = await GetAsync(this.sharedClient, this.GetEventMessageTypesUri);
            List<EventMessageType> MessageTypes = JsonSerializer.Deserialize<List<EventMessageType>>(response);
            return MessageTypes;
        }

        async public Task<List<EventMessage>> GetEventMessages()
        {
            var response = await GetAsync(this.sharedClient, this.GetEventMessagesUri);
            List<EventMessage> Messages = JsonSerializer.Deserialize<List<EventMessage>>(response);
            return Messages;
        }

        async public Task<List<Unidad>> GetUnidades()
        {
            var response = await GetAsync(this.sharedClient, this.GetUnidadesUri);
            List<Unidad> Unidades = JsonSerializer.Deserialize<List<Unidad>>(response);
            return Unidades;
        }

        async public Task<List<Cuartel>> GetCuarteles()
        {
            var response = await GetAsync(this.sharedClient, this.GetCuartelesUri);
            List<Cuartel> Cuarteles = JsonSerializer.Deserialize<List<Cuartel>>(response);
            return Cuarteles;
        }

        async public Task<bool> SetEventMessageToEmailSended( EventMessage Message )
        {
            
            var formContent = new FormUrlEncodedContent(new[]
            {
                        new KeyValuePair<string, string>("Id", Message.Id ),
                        new KeyValuePair<string, string>("EmailSended", "1")
                    });

            // Send the POST request
            HttpResponseMessage responsePost = await this.sharedClient.PostAsync(
                this.UpdateEventMessageUri, formContent

            );

            return responsePost.IsSuccessStatusCode;       
            
        }




        async Task<String> GetAsync(HttpClient httpClient, String Endpoint)
        {
            using HttpResponseMessage response = await httpClient.GetAsync(Endpoint);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            return jsonResponse;
        }



        public  void PostDataToSmartbox( string data)
        {
             this.sharedClient.GetAsync(this.PostDataAddress + '?' + PostDataKey+ "=" + data);
            return;
        }
        public  void NotifyActivity()
        {
             this.sharedClient.GetAsync(this.ActivityMonitorAddress + '?' + ActivityMonitorKey + "=" + AppName);
            return;
        }

    }
}
