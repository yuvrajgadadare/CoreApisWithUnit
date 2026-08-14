using CoreApisWithUnit.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;
using System.Text.Json;

namespace UnitTestingForApis
{
    public class UnitTest1
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient client;

        public UnitTest1()
        {
            _factory = new WebApplicationFactory<Program>();
            //  _factory = factory;
            client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetApiTest()
        {
            var response = await client.GetAsync("/api/student");
            //int SCode = (int)response.StatusCode;
            //Assert.Equal(200, SCode);
            Assert.Equal("OK", response.StatusCode.ToString());
        }

        //[Fact]
        //public async Task GetByIdTest()
        //{
        //    var response = await client.GetAsync("/api/student/22");
        //    //Assert.Equal("OK", response.StatusCode.ToString());
        //    Assert.Equal(200, (int)response.StatusCode);
        //}
        //[Theory]
        //[InlineData(2,200)]
        //[InlineData(22,204)]
        //[InlineData(1,200)]
        //[InlineData(4,200)]
        //[InlineData(41,204)]
        //public async Task GetByIdTest(int id, int Expected)
        //{
        //    var response = await client.GetAsync($"/api/student/{id}");
        //    //Assert.Equal("OK", response.StatusCode.ToString());
        //    Assert.Equal(Expected, (int)response.StatusCode);
        //}


        [Fact]
        public async Task PostApiTest()
        {
            var obj = new Student() { RollNo=8, StudentName="Sourav", Qualification="BCA", Percentage=92 };
            //client.DefaultRequestHeaders.Add("ContentType", "application/json");
            string jsonstring = JsonSerializer.Serialize(obj);

            var response = await client.PostAsync($"/api/student",new StringContent(jsonstring,Encoding.UTF8,"application/json"));
            Assert.Equal(200, (int)response.StatusCode);
        }

    }
}
