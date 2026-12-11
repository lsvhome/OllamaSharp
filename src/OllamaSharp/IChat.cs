using OllamaSharp.Models;
using OllamaSharp.Models.Chat;
using OllamaSharp.Tools;

namespace OllamaSharp;

/// <summary>
/// An interface for a chat helper that handles the chat logic.
/// </summary>
public interface IChat
{
	/// <summary>
	/// Event that gets fired before a message is sent to the AI model.
	/// </summary>
	event EventHandler<MessageEventArgs>? OnBeforeSend;

	/// <summary>
	/// Event that gets fired for each token that the AI model is thinking.
	/// </summary>
	event EventHandler<ChatEventArgs>? OnThink;

	/// <summary>
	/// Event that gets fired when the AI model is thinking.
	/// </summary>
	event EventHandler<ChatEventArgs>? OnThought;

	/// <summary>
	/// Gets fired when the AI model wants to invoke a tool.
	/// </summary>
	event EventHandler<ToolCallEventArgs>? OnToolCall;

	/// <summary>
	/// Gets fired after a tool was invoked and the result is available.
	/// </summary>
	event EventHandler<ToolResultEventArgs>? OnToolResult;

	/// <summary>
	/// Event that gets fired when a message is processed.
	/// </summary>
	event EventHandler<MessageEventArgs>? OnMessage;

	/// <summary>
	/// Gets or sets the messages of the chat history
	/// </summary>
	List<Message> Messages { get; set; }

	/// <summary>
	/// Gets or sets the AI model to chat with
	/// </summary>
	string Model { get; set; }

	/// <summary>
	/// Gets or sets the RequestOptions to chat with
	/// </summary>
	RequestOptions? Options { get; set; }

	/// <summary>
	/// Gets or sets the class instance that invokes provided tools requested by the AI model
	/// </summary>
	IToolInvoker ToolInvoker { get; set; }

	/// <summary>
	/// A value to enable or disable thinking.
	/// </summary>
	ThinkValue? Think { get; set; }

	/// <summary>
	/// Allow recursive tool calls when a model decides to call different tools after each other.
	/// </summary>
	bool AllowRecursiveToolCalls { get; set; }

	IAsyncEnumerable<string> SendAsync(string message, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsync(string message, IEnumerable<IEnumerable<byte>>? imagesAsBytes, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsync(string message, IEnumerable<string>? imagesAsBase64, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsync(string message, IEnumerable<object>? tools, IEnumerable<string>? imagesAsBase64 = null, object? format = null, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<IEnumerable<byte>>? imagesAsBytes, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<string>? imagesAsBase64, object? state = null, CancellationToken cancellationToken = default);
	IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<object>? tools, IEnumerable<string>? imagesAsBase64 = null, object? format = null, object? state = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Event arguments for chat events.
/// </summary>
public class ChatEventArgs : EventArgs
{
	/// <summary>
	/// The text content of the thinking process.
	/// </summary>
	public string? Text { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for tool result events.
/// </summary>
public class ToolResultEventArgs : EventArgs
{
	/// <summary>
	/// The result of the tool invocation.
	/// </summary>
	public ToolResult? ToolResult { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for tool call events.
/// </summary>
public class ToolCallEventArgs : EventArgs
{
	/// <summary>
	/// The tool call requested by the AI model.
	/// </summary>
	public Message.ToolCall? ToolCall { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for message events.
/// </summary>
public class MessageEventArgs : EventArgs
{
	/// <summary>
	/// The message associated with the event.
	/// </summary>
	public Message? Message { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for chat message events.
/// </summary>
public class ChatMessageEventArgs : EventArgs
{
	/// <summary>
	/// The chat message associated with the event.
	/// </summary>
	public Microsoft.Extensions.AI.ChatMessage? ChatMessage { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for chat response events.
/// </summary>
public class ChatResponseEventArgs : EventArgs
{
	/// <summary>
	/// The chat response associated with the event.
	/// </summary>
	public Microsoft.Extensions.AI.ChatResponse? ChatResponse { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}

/// <summary>
/// Event arguments for chat  tool approval request events.
/// </summary>
public class ToolApprovalRequestContentEventArgs : EventArgs
{
	/// <summary>
	/// The chat response associated with the event.
	/// </summary>
	public IEnumerable<Microsoft.Extensions.AI.ToolApprovalRequestContent> ToolApprovalRequestContents { get; set; }
	/// <summary>
	/// The state object associated with the event.
	/// </summary>
	public object? State { get; set; }
}
