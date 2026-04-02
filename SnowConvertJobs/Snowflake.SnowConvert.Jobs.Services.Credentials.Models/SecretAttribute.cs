using System;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class SecretAttribute : Attribute
{
}
