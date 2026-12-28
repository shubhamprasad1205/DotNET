using System.ComponentModel;

namespace _13Demo_ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Channel = new YouTubeChannel("CDAC-IET");

            var John = new Subscriber("John");
            var David = new Subscriber("David");
            var Alice = new Subscriber("Alice");

            //subscriber
            Channel.NewVideoUploaded += John.ReceiveNotification;
            Channel.NewVideoUploaded += David.ReceiveNotification;
            Channel.NewVideoUploaded += Alice.ReceiveNotification;

            Channel.UploadVideo("OOPS Concept video");

            Console.WriteLine("\n\nAlice unsubscribed");
            Channel.NewVideoUploaded -= Alice.ReceiveNotification;

            Channel.UploadVideo("CSharp video");

            
        }

        public class YouTubeChannel
        {
            private String _ChannelName;
            public YouTubeChannel(string name)
            {
                _ChannelName = name;
            }

            //delegate
            public delegate void videoUploadHandler(string videoTitle);
            //event
            public event videoUploadHandler NewVideoUploaded;

            public void UploadVideo(string videoTitle)
            {
                Console.WriteLine($"{_ChannelName} uploaded a new video: {videoTitle}");
                NewVideoUploaded?.Invoke(videoTitle);
            }
        }

        public class Subscriber
        {
            private string _SubscriberName;
            public Subscriber(string name)
            {
                _SubscriberName = name;
            }

            public void ReceiveNotification(string videoTitle)
            {
                Console.WriteLine($"{_SubscriberName} you have received notification: New video uploaded {videoTitle}");
            }
        }
    }
}
