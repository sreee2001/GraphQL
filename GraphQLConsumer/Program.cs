using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GraphQLConsumer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            string graphqlEndpoint = "http://localhost:5258/graphql"; // Change port if needed
            string query = @"{ firewallRules { ruleName enabled direction action profile localIP remoteIP protocol localPort remotePort } }";

            var requestBody = new
            {
                query = query
            };

            using var client = new HttpClient();
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(graphqlEndpoint, content);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();
            //Console.WriteLine("GraphQL Response:");
            //Console.WriteLine(responseString);

            // Optionally, deserialize the response
            var jsonDoc = JsonDocument.Parse(responseString);
            var rules = jsonDoc.RootElement.GetProperty("data").GetProperty("firewallRules");
            var ruleList = new List<object>();
            foreach (var rule in rules.EnumerateArray())
            {
                ruleList.Add(new
                {
                    ruleName = rule.GetProperty("ruleName").ToString(),
                    enabled = rule.GetProperty("enabled").ToString(),
                    direction = rule.GetProperty("direction").ToString(),
                    action = rule.GetProperty("action").ToString(),
                    profile = rule.GetProperty("profile").ToString(),
                    localIP = rule.GetProperty("localIP").ToString(),
                    remoteIP = rule.GetProperty("remoteIP").ToString(),
                    protocol = rule.GetProperty("protocol").ToString(),
                    localPort = rule.GetProperty("localPort").ToString(),
                    remotePort = rule.GetProperty("remotePort").ToString()
                });
            }
            Console.WriteLine(JsonSerializer.Serialize(ruleList, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}