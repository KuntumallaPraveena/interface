using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace @interface
{
    interface Inokia1
    {
        void calling();
        void receiving();
        void sendmessage();
        void endcall();
    }
    class Nokia1100 : Inokia1
    {
        public void calling()
        {
            Console.WriteLine("Calling from Nokia1100");
        }
        public void receiving()
        {
            Console.WriteLine("Receiving Call from Nokia1100");
        }
        public void sendmessage()
        {
            Console.WriteLine("Sending message from Nokia1100");
        }
        public void endcall()
        {
            Console.WriteLine("Ending call from Nokia1100");
        }
    }
    interface Inokia2
    {
        void wifi();
        void videocall();
    }
    class Nokia3210:Inokia1,Inokia2
    {
        public void calling()
        {
            Console.WriteLine("Calling from Nokia3210");
        }
        public void receiving()
        {
            Console.WriteLine("Receiving Call from Nokia3210");
        }
        public void sendmessage()
        {
            Console.WriteLine("Sending message from Nokia3210");
        }
        public void endcall()
        {
            Console.WriteLine("Ending call from Nokia3210");
        }
        public void wifi()
        {
            Console.WriteLine("Wifi using on Nokia3210");
        }
        public void videocall()
        {
            Console.WriteLine("Video Calling from Nokia3210");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Inokia1 n1 = new Nokia1100();
            n1.calling();
            n1.receiving();
            n1.sendmessage();
            n1.endcall();
            Console.WriteLine("-------------------------------------------------------");
            n1 = new Nokia3210();
            n1.calling();
            n1.receiving(); 
            n1.sendmessage();
            n1.endcall();
            Inokia2 n2 = new Nokia3210();
            n2.wifi();
            n2.videocall();
        }
    }
}
