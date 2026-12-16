using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartboxMqttService
{
    internal class SmartboxService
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
        }

        private HttpClient sharedClient;
        private string PostDataAddress;
        private string PostDataKey;
        private string ActivityMonitorAddress;
        private string ActivityMonitorKey;
        private string AppName;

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
