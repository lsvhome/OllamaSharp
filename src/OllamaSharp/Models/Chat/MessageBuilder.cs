using System.Text;

namespace OllamaSharp.Models.Chat;

/// <summary>
/// A builder class for constructing a <see cref="Message"/> by appending multiple message chunks.
/// </summary>
public class MessageBuilder
{
	private readonly StringBuilder _contentBuilder = new();
	private readonly StringBuilder _thinkContentBuilder = new();
	private List<string> _images = [];
	private List<Message.ToolCall> _toolCalls = [];

	/// <summary>
	/// Appends a chat response stream chunk to the message under construction.
	/// </summary>
	/// <param name="chunk">The <see cref="ChatResponseStream"/> instance containing a message and additional data to append. If the message is <c>null</c>, no operation is performed.</param>
	public void Append(ChatResponseStream? chunk)
	{
		if (chunk?.Message is null)
			return;

		AppendText(chunk.Message.Content);
		AppendThinking(chunk.Message.Thinking);
		Role = chunk.Message.Role;

		_images.AddRangeIfNotNull(chunk.Message.Images);
		_toolCalls.AddRangeIfNotNull(chunk.Message.ToolCalls);
	}

	/// <summary>
	/// Appends text content to the message under construction.
	/// </summary>
	/// <param name="text">The text content to append. If <c>null</c>, no operation is performed.</param>
	public void AppendText(string? text)
	{
		if (text == null)
			return;
		_contentBuilder.Append(text);
	}

	/// <summary>
	/// Appends thinking content to the message under construction.
	/// </summary>
	/// <param name="text">The thinking content to append. If <c>null</c>, no operation is performed.</param>
	public void AppendThinking(string? text)
	{
		if (text == null)
			return;
		_thinkContentBuilder.Append(text);
	}

	/// <summary>
	/// Appends a tool call to the message under construction.
	/// </summary>
	/// <param name="toolCall">The tool call to append. If <c>null</c>, no operation is performed.</param>
	public void AppendToolCall(Message.ToolCall? toolCall)
	{
		if (toolCall == null)
			return;
		_toolCalls.Add(toolCall);
	}

	/// <summary>
	/// Converts the current state of the message builder into a <see cref="Message"/> object.
	/// </summary>
	/// <returns>A <see cref="Message"/> instance.</returns>
	public Message ToMessage() => new() { Content = _contentBuilder.ToString(), Thinking = _thinkContentBuilder.ToString(), Images = _images.ToArray(), Role = Role, ToolCalls = _toolCalls };

	/// <summary>
	/// Represents the role associated with a chat message.
	/// </summary>
	public ChatRole? Role { get; set; }

	/// <summary>
	/// Represents the collection of image references included in a message.
	/// </summary>
	public IReadOnlyCollection<string>? Images { get; }

	/// <summary>
	/// Represents the collection of tool calls associated with a chat message.
	/// </summary>
	public IReadOnlyCollection<Message.ToolCall>? ToolCalls { get; }

	/// <summary>
	/// Indicates whether the current <see cref="MessageBuilder"/> instance contains any content, images, or tool calls.
	/// </summary>
	public bool HasValue => _contentBuilder.Length > 0 || _thinkContentBuilder.Length > 0 || _toolCalls.Any() || _images.Any();
}
