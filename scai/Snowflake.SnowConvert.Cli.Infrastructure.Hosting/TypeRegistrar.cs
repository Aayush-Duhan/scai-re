using System;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Hosting;

[ExcludeFromCodeCoverage]
public sealed class TypeRegistrar : ITypeRegistrar
{
	private sealed class TypeResolver : ITypeResolver
	{
		private readonly IServiceProvider _provider;

		public TypeResolver(IServiceProvider provider)
		{
			_provider = provider;
		}

		public object? Resolve(Type? type)
		{
			if (!(type == null))
			{
				return _provider.GetService(type);
			}
			return null;
		}

		public void Dispose()
		{
			if (_provider is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private readonly IServiceProvider _provider;

	public TypeRegistrar(IServiceProvider provider)
	{
		_provider = provider;
	}

	public ITypeResolver Build()
	{
		return new TypeResolver(_provider);
	}

	public void Register(Type service, Type implementation)
	{
	}

	public void RegisterInstance(Type service, object implementation)
	{
	}

	public void RegisterLazy(Type service, Func<object> factory)
	{
	}
}
