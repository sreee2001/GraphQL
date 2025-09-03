using HotChocolate;
using HotChocolate.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Collections.Generic;

namespace AdvancedUsage
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add GraphQL services
            builder.Services
                .AddGraphQLServer()
                .AddQueryType<Query>();

            var app = builder.Build();

            app.MapGraphQL();

            app.Run();
        }
    }

    public class Query
    {
        public IEnumerable<FirewallRule> GetFirewallRules()
        {
            var rules = new List<FirewallRule>();
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "netsh",
                    Arguments = "advfirewall firewall show rule name=all",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string? line;
            FirewallRule? currentRule = null;
            while ((line = process.StandardOutput.ReadLine()) != null)
            {
                if (line.StartsWith("Rule Name:"))
                {
                    if (currentRule != null)
                        rules.Add(currentRule);
                    currentRule = new FirewallRule { RuleName = line[10..].Trim() };
                }
                else if (currentRule != null)
                {
                    if (line.StartsWith("Enabled:"))
                        currentRule.Enabled = line[8..].Trim();
                    else if (line.StartsWith("Direction:"))
                        currentRule.Direction = line[10..].Trim();
                    else if (line.StartsWith("Action:"))
                        currentRule.Action = line[7..].Trim();
                    else if (line.StartsWith("Profile:"))
                        currentRule.Profile = line[8..].Trim();
                    else if (line.StartsWith("LocalIP:"))
                        currentRule.LocalIP = line[8..].Trim();
                    else if (line.StartsWith("RemoteIP:"))
                        currentRule.RemoteIP = line[9..].Trim();
                    else if (line.StartsWith("Protocol:"))
                        currentRule.Protocol = line[9..].Trim();
                    else if (line.StartsWith("LocalPort:"))
                        currentRule.LocalPort = line[10..].Trim();
                    else if (line.StartsWith("RemotePort:"))
                        currentRule.RemotePort = line[11..].Trim();
                }
            }
            if (currentRule != null)
                rules.Add(currentRule);
            process.WaitForExit();
            return rules;
        }
    }

    public class FirewallRule
    {
        public string? RuleName { get; set; }
        public string? Enabled { get; set; }
        public string? Direction { get; set; }
        public string? Action { get; set; }
        public string? Profile { get; set; }
        public string? LocalIP { get; set; }
        public string? RemoteIP { get; set; }
        public string? Protocol { get; set; }
        public string? LocalPort { get; set; }
        public string? RemotePort { get; set; }
    }
}
