using Snowflake.AiVerification.Models.Status;

namespace Snowflake.AiVerification.Interfaces;

public delegate void StatusChangedEventHandler(object sender, JobStatus update);
