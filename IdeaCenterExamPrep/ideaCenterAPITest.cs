using System;
using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using IdeaCenterExamPrep.Models;


namespace RestSharpTests;

[TestFixture]
public class Tests
{
    private RestClient _client;
    private const string BaseUrl = "http://144.91.123.158:82/";
    private static string lastCreatedIdeaId;
    private const string staticToken = "";
    private const string loginEmail = "ani09876@example.com";
    private const string loginPassword = "123456789";

    [OneTimeSetUp]
    public void Setup()
    {
        string jwtToken;

        if (!string.IsNullOrEmpty(staticToken))
        {
            jwtToken = staticToken;
        }
        else
        {
            jwtToken = GetJwtToken(loginEmail, loginPassword);
        }

        var options = new RestClientOptions(BaseUrl)
        {
            Authenticator = new JwtAuthenticator(jwtToken),
        };
        this._client = new RestClient(options);
    }

    private string GetJwtToken(string email, string password)
    {
        var tempClient = new RestClient(BaseUrl);
        var request = new RestRequest("api/User/Authentication", Method.Post);
        request.AddJsonBody(new { email, password });

        var response = tempClient.Execute(request);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var token = content.GetProperty("accessToken").GetString();

            if (!string.IsNullOrWhiteSpace(token))
            {
                return token;
            }
            else
            {
                throw new InvalidOperationException("JWT token is null or empty.");
            }
        }
        else
        {
            throw new InvalidOperationException($"Failed to get JWT token. Status code: {response.StatusCode}");
        }

    }
    // all test here 
    [Order(1)]
    [Test]
    public void CreateIdeaWithRequiredFields_ShouldreturnSuccessTest()
    {
        // Prepare the test data
        var ideaRequest = new IdeaDTO
        {
            Title = "New Idea",
            Description = "This is a new idea.",
            Url = "https://]~#-x]S4`>_.M|KHUn3BtWncfAM!7U`\\HoyaT0O.vt?`g,oN=>C5A'u>Z1[hWs`O-T#f,6.jpg",
            //Url = "https://placehold.co/600x400.png"
        };

        // Create the POST request
        var request = new RestRequest("api/Idea/Create", Method.Post);
        request.AddJsonBody(ideaRequest);

        // Execute the request
        var response = _client.Execute(request);

        Console.WriteLine($"Status code: {response.StatusCode}");
        Console.WriteLine($"Response body: {response.Content}");

        // Verify the status code
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "Expected status code 200 OK.");

        // Deserialize the response
        var createResponse = JsonSerializer.Deserialize<ApiResponseDTO>(
            response.Content);

        // Verify that the deserialized response is not null
        Assert.That(createResponse, Is.Not.Null);

        // Verify the response message
        Assert.That(createResponse.Msg, Is.EqualTo("Successfully created!"),
            "Expected message 'Successfully created!'.");

        // Save the ID for subsequent tests
        lastCreatedIdeaId = createResponse.Id;
    }

    [Order(2)]
    [Test]
    public void GetAllIdeas_ShouldReturnListOfIdesTest()
    {
        // Create a test to send a GET request to list all ideas.
        var request = new RestRequest("api/Idea/All", Method.Get); // Execute the request
        var response = _client.Execute(request);
        var responseItems = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);

        // Assert that the response status code is OK (200).

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "Expected status code 200 OK.");

        // Assert that the response contains a non-empty array.
        Assert.That(responseItems, Is.Not.Null, "Expected a non-null response.");
        Assert.That(responseItems, Is.Not.Empty, "Expected a non-empty array of ideas.");

        lastCreatedIdeaId = responseItems.Last().Id; // Store the id of the last created idea in a static member of the test class to maintain its value between test runs.

    }

    [Order(3)]
    [Test]
    public void EditExistingIdea_ShouldReturnSuccessTest()
    {
        var editRequest = new IdeaDTO
        {
            Title = "Edited Idea",
            Description = "This is an edited idea.",
            Url = ""
        };
        // Create a test that sends a PUT request to edit the idea.
        // Use the id that you stored in the previous request as a query parameter.
        var request = new RestRequest($"api/Idea/Edit", Method.Put);
        request.AddQueryParameter("ideaId", lastCreatedIdeaId);
        request.AddJsonBody(editRequest);

        var response = _client.Execute(request);
        var editResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        // Assert that the response status code is OK (200).
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                    "Expected status code 200 OK.");
        // Assert that the response message indicates the idea was "Successfully edited".
        Assert.That(editResponse.Msg, Is.EqualTo("Edited successfully"),
                    "Expected message 'Edited successfully'.");

    }

    [Order(4)]
    [Test]
    public void DeleteIdea_ShouldReturnSuccessTest()
    {
        // Create a test that sends a DELETE request.
        // Use the id that you stored in the "Get All Ideas" request as a query parameter.
        // Assert that the response status code is OK (200).
        // Confirm that the response contains "The idea is deleted!". 
        // * Keep in mind that the response in not a json object, but a string!

        // Create a test that sends a DELETE request to delete the idea.
        // Use the id that you stored in the previous request as a query parameter.
        var request = new RestRequest($"api/Idea/Delete", Method.Delete);
        request.AddQueryParameter("ideaId", lastCreatedIdeaId);

        var response = _client.Execute(request);

        // Assert that the response status code is OK (200).
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                    "Expected status code 200 OK.");
        // Assert that the response message indicates the idea was "The idea is deleted!".
        Assert.That(response.Content, Does.Contain("The idea is deleted!"),
                    "Expected message 'The idea is deleted!'.");
    }
    [Order(5)]
    [Test]
    public void CreateIdeaWithoutRequiredFields_TitleDescription_Test()
    {
        // Prepare the test data with missing required fields (title and description).
        var ideaRequest = new IdeaDTO
        {
            Title = "", // Missing title
            Description = "", // Missing description
            Url = ""
        };

        // Create the POST request
        var request = new RestRequest("api/Idea/Create", Method.Post);
        request.AddJsonBody(ideaRequest);

        // Execute the request
        var response = _client.Execute(request);

        // Verify the status code is BadRequest (400)
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest),
            "Expected status code 400 Bad Request.");

        // Verify the response message indicates missing required fields. Няма го по условие
        //  Assert.That(errorResponse.Msg, Does.Contain("Title and Description are required"),
        //    "Expected message indicating missing required fields.");
    }

    [Order(6)]
    [Test]

    public void EditNonExistingIdea_ShouldReturnBadRequest()
    {
        // Use a non-existing idea ID for the test
        string nonExistingIdeaId = "123";
        var editRequest = new IdeaDTO
        {
            Title = "Edited Non-Existing Idea",
            Description = "This is an edited non-existing idea.",
            Url = ""
        };

        var request = new RestRequest($"api/Idea/Edit", Method.Put);
        request.AddQueryParameter("ideaId", nonExistingIdeaId);
        request.AddJsonBody(editRequest);

        var response = _client.Execute(request);

        // Assert that the response status code is BadRequest (400).
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest),
                    "Expected status code 400 Bad Request.");
        Assert.That(response.Content, Does.Contain("There is no such idea!"));
    }

[Order(7)]
[Test]
public void DeleteNonExistingIdea_ShouldReturnBadRequest()
    {
        // Use a non-existing idea ID for the test
        string nonExistingIdeaId = "123";

        var request = new RestRequest($"api/Idea/Delete", Method.Delete);
        request.AddQueryParameter("ideaId", nonExistingIdeaId);

        var response = _client.Execute(request);

        // Assert that the response status code is BadRequest (400).
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest),
                    "Expected status code 400 Bad Request.");
        Assert.That(response.Content, Does.Contain("There is no such idea!"));
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        this._client?.Dispose();
    }

}
