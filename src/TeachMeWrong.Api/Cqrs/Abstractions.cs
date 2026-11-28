using MediatR;

namespace TeachMeWrong.Api.Cqrs;

/// <summary>Write operation (create / update / delete / side-effect).</summary>
public interface ICommand<out TResponse> : IRequest<TResponse>;

/// <summary>Read operation.</summary>
public interface IQuery<out TResponse> : IRequest<TResponse>;
