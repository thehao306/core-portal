using System;
using CenIT.TinhUy.Module.BackEnd.Cores.Caches.Sys;
using Quartz;
using Quartz.Impl;

namespace CenIT.TinhUy.WebApp.Jobs
{
    public class JobSendNewsForRegisterEmailSchedule
    {
        public static void Start()
        {
            SysConfigCache sysConfigCache = new SysConfigCache();
            //cấu hình thời gian
            IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
            scheduler.Start();

            IJobDetail job = JobBuilder.Create<JobSendNewsForRegisterEmail>().Build();

            //Thời gian chạy job
            var timerun = sysConfigCache.GetViaKey("TimeRunJobSendNewForEmail").ConfigValue;


            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity("JobSendNewsForRegisterEmailTrigger", "JobSendNewsForRegisterEmailGroup")
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithIntervalInHours(Int32.Parse(timerun))
                    .RepeatForever())
                .Build();

            scheduler.ScheduleJob(job, trigger);
        }
    }
}