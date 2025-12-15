//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Threading;
//using System.Threading.Tasks;



//namespace IdeaNest.Components.Services
//{
//    public class PostSchedulerService : BackgroundService
//    {
//        private readonly IServiceScopeFactory _scopeFactory;
//        private readonly ILogger<PostSchedulerService> _logger;

//        public PostSchedulerService(IServiceScopeFactory scopeFactory, ILogger<PostSchedulerService> logger)
//        {
//            _scopeFactory = scopeFactory;
//            _logger = logger;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    using var scope = _scopeFactory.CreateScope();
//                    var postService = scope.ServiceProvider.GetRequiredService<PostService>();

//                    await postService.PublishScheduledPostsAsync();
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error publishing scheduled posts");
//                }

//                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Check every 5 minutes
//            }
//        }


//    }
//}
