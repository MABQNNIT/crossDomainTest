//using Microsoft.Extensions.DependencyInjection;
//using Star.Foundation.CrossDomainTestFramework;
//using Star.Foundation.CrossDomainTestFramework.EventHandling;
//using System;
//using System.Threading.Tasks;

//namespace Star.CrossDomainTest.Infrastructure.Helpers
//{
//    //This must be static for now as it should be able to handle 
//    public static class EventHandlerExecutedListener
//    {
//        private static readonly IEventHandlerExecutedListener? Listener;

//        public static event EventHandler<EventHandlerExecutedEventArgs>? EventHandlerExecuted;

//        static EventHandlerExecutedListener()
//        {
//            IServiceCollection services = new ServiceCollection();
//            services.AddCrossSiteTestFramework();
//            IServiceProvider serviceProvider = services.BuildServiceProvider();
//            Listener = serviceProvider.GetRequiredService<IEventHandlerExecutedListener>();

//            Listener.EventHandlerExecuted += Listener_EventHandlerExecuted;
//            Listener.Start(Constants.CallbackUrl);
//        }

//        private static void Listener_EventHandlerExecuted(object? sender, EventHandlerExecutedEventArgs args)
//        {
//            Task.Run(() => EventHandlerExecuted?.Invoke(sender, args));
//        }
//    }
//}