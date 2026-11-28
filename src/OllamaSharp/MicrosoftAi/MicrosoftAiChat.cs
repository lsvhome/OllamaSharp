using Microsoft.Extensions.AI;
using OllamaSharp.Models;
using OllamaSharp.Models.Chat;
using OllamaSharp.Tools;
using System.Runtime.CompilerServices;
using System.Text.Json;

using ChatRole = OllamaSharp.Models.Chat.ChatRole;

namespace OllamaSharp.MicrosoftAi;

/// <summary>
/// An implementation of <see cref="IChat"/> using <see cref="IChatClient"/> from Microsoft.Extensions.AI.
/// </summary>
public class MicrosoftAiChat : IChat
{
	private readonly IChatClient _client;
	private readonly JsonSerializerOptions _serializerOptions;

	public MicrosoftAiChat(IChatClient client, JsonSerializerOptions? serializerOptions = null)
	{
		_client = client ?? throw new ArgumentNullException(nameof(client));
		_serializerOptions = serializerOptions ?? JsonSerializerOptions.Default;
	}

	public event EventHandler<MessageEventArgs>? OnBeforeSend;
	public event EventHandler<ChatEventArgs>? OnThink;
	public event EventHandler<ChatEventArgs>? OnThought;
	public event EventHandler<ToolCallEventArgs>? OnToolCall;
	public event EventHandler<ToolResultEventArgs>? OnToolResult;
	public event EventHandler<MessageEventArgs>? OnMessage;

	public List<Message> Messages { get; set; } = [];
	public string Model { get; set; } = string.Empty;
	public RequestOptions? Options { get; set; }
	public IToolInvoker ToolInvoker { get; set; } = new DefaultToolInvoker();
	public ThinkValue? Think { get; set; }
	public bool AllowRecursiveToolCalls { get; set; } = true;

	public IAsyncEnumerable<string> SendAsync(string message, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsync(string message, IEnumerable<IEnumerable<byte>>? imagesAsBytes, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsync(string message, IEnumerable<string>? imagesAsBase64, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsync(string message, IEnumerable<object>? tools, IEnumerable<string>? imagesAsBase64 = null, object? format = null, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<IEnumerable<byte>>? imagesAsBytes, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<string>? imagesAsBase64, object? state = null, CancellationToken cancellationToken = default)
		=> throw new NotImplementedException();

	public async IAsyncEnumerable<string> SendAsAsync(ChatRole role, string message, IEnumerable<object>? tools, IEnumerable<string>? imagesAsBase64 = null, object? format = null, object? state = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
	{
		yield break;
	}
}
