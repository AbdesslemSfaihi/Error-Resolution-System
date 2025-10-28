using System.Collections.Generic;

// Define the ChatGptResponse class
public class ChatGptResponse
{
    public List<ChatGptChoice> choices { get; set; }
}

public class ChatGptChoice
{
    public string text { get; set; }
    // Add any other properties you may need from the API response
}
