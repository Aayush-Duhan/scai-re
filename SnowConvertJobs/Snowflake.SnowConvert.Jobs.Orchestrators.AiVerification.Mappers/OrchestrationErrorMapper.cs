using System.Collections.Generic;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Mappers;

public static class OrchestrationErrorMapper
{
	public static JobError MapOrchestrationErrorToJobError(BaseOrchestrationError? error)
	{
		if (error == null)
		{
			return new JobError
			{
				Kind = JobErrorKind.Unexpected,
				Message = "Unknown error occurred"
			};
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object> { ["kind"] = error.Kind };
		if (!string.IsNullOrEmpty(error.InternalMessage))
		{
			dictionary["internalMessage"] = error.InternalMessage;
		}
		if (!(error is UnavailableDatabaseError unavailableDatabaseError))
		{
			if (!(error is UnavailableSchemaError unavailableSchemaError))
			{
				if (!(error is UnavailableObjectError unavailableObjectError))
				{
					if (!(error is UnavailableComputePoolError unavailableComputePoolError))
					{
						if (error is UnavailableImageError unavailableImageError)
						{
							dictionary["database"] = unavailableImageError.Database;
							dictionary["schema"] = unavailableImageError.Schema;
							dictionary["imageRepository"] = unavailableImageError.ImageRepository;
							dictionary["imageName"] = unavailableImageError.ImageName;
							dictionary["imageTag"] = unavailableImageError.ImageTag;
						}
					}
					else
					{
						dictionary["computePool"] = unavailableComputePoolError.ComputePoolName;
					}
				}
				else
				{
					dictionary["database"] = unavailableObjectError.Database;
					dictionary["schema"] = unavailableObjectError.Schema;
					dictionary["name"] = unavailableObjectError.Name;
				}
			}
			else
			{
				dictionary["database"] = unavailableSchemaError.Database;
				dictionary["schema"] = unavailableSchemaError.Schema;
			}
		}
		else
		{
			dictionary["database"] = unavailableDatabaseError.Database;
		}
		return new JobError
		{
			Kind = DetermineJobErrorKind(error),
			Message = error.GenerateMessageForLog(),
			Details = dictionary
		};
	}

	private static JobErrorKind DetermineJobErrorKind(BaseOrchestrationError error)
	{
		if (!(error is SnowflakeConnectionError))
		{
			if (!(error is UnavailableDatabaseError))
			{
				if (!(error is UnavailableSchemaError))
				{
					if (!(error is UnavailableObjectError))
					{
						if (!(error is UnavailableComputePoolError))
						{
							if (!(error is UnavailableImageError))
							{
								if (error is UnexpectedError)
								{
									return JobErrorKind.Unexpected;
								}
								return JobErrorKind.Unexpected;
							}
							return JobErrorKind.Configuration;
						}
						return JobErrorKind.Configuration;
					}
					return JobErrorKind.Configuration;
				}
				return JobErrorKind.Configuration;
			}
			return JobErrorKind.Configuration;
		}
		return JobErrorKind.Connection;
	}

	public static BaseOrchestrationError GenerateErrorFromMessage(string? errorMessage, ImageIdentifier? imageToBeUsed = null)
	{
		if (string.IsNullOrWhiteSpace(errorMessage))
		{
			return new UnexpectedError
			{
				InternalMessage = "No error message provided."
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingComputePool(errorMessage) || SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnComputePool(errorMessage))
		{
			return new UnavailableComputePoolError
			{
				ComputePoolName = "AI_MIGRATOR_COMPUTE_POOL",
				InternalMessage = errorMessage
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingImageRepository(errorMessage))
		{
			return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.JobImage.ImageRepository, errorMessage);
		}
		if (imageToBeUsed.HasValue && SnowflakeMessagesInterpreter.OperationFailedDueToMissingImage(errorMessage))
		{
			return UnavailableImageError.FromImageIdentifier(imageToBeUsed.Value, errorMessage);
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToUnavailableStage(errorMessage))
		{
			if (errorMessage.Contains(SnowflakeAccountConstants.InputStage.AsFullyQualifiedName))
			{
				return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.InputStage, errorMessage);
			}
			if (errorMessage.Contains(SnowflakeAccountConstants.OutputStage.AsFullyQualifiedName))
			{
				return UnavailableObjectError.FromIdentifier(SnowflakeAccountConstants.OutputStage, errorMessage);
			}
			return new UnexpectedError
			{
				InternalMessage = "Stage unavailable: " + errorMessage
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToMissingDatabase(errorMessage) || SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnDatabase(errorMessage))
		{
			return new UnavailableDatabaseError
			{
				Database = "SNOWCONVERT_AI",
				InternalMessage = errorMessage
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToInsufficientPrivilegesOnSchema(errorMessage))
		{
			return new UnavailableSchemaError
			{
				Database = "SNOWCONVERT_AI",
				Schema = "PUBLIC",
				InternalMessage = errorMessage
			};
		}
		if (SnowflakeMessagesInterpreter.OperationFailedDueToConnectionError(errorMessage) || SnowflakeMessagesInterpreter.OperationFailedDueIncorrectCredentials(errorMessage))
		{
			return new SnowflakeConnectionError
			{
				InternalMessage = errorMessage
			};
		}
		return new UnexpectedError
		{
			InternalMessage = errorMessage
		};
	}

	public static JobResult<T> ToJobResult<T>(BaseOrchestrationError error)
	{
		JobError jobError = MapOrchestrationErrorToJobError(error);
		return JobResult<T>.Failure(jobError.Kind, jobError.Message, jobError.Details);
	}

	public static JobResult<T> ToJobResult<T>(PartialOrchestrationResult result)
	{
		if (result.Ok || result.Errors.Length == 0)
		{
			return JobResult<T>.Failure(JobErrorKind.Unexpected, "Unknown error occurred");
		}
		return ToJobResult<T>(result.Errors[0]);
	}
}
