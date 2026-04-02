using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Snowflake.SnowConvert.Cli.Services.Reports;

[ExcludeFromCodeCoverage]
public class EwiSummary
{
	private readonly Lazy<int> totalEwiInstances;

	private readonly Lazy<int> totalFdmInstances;

	private readonly Lazy<int> totalPrfInstances;

	private readonly Lazy<int> totalOosInstances;

	public IReadOnlyList<EwiSummaryEntry> Ewis { get; init; } = Array.Empty<EwiSummaryEntry>();

	public IReadOnlyList<EwiSummaryEntry> Fdms { get; init; } = Array.Empty<EwiSummaryEntry>();

	public IReadOnlyList<EwiSummaryEntry> Prfs { get; init; } = Array.Empty<EwiSummaryEntry>();

	public IReadOnlyList<EwiSummaryEntry> Ooss { get; init; } = Array.Empty<EwiSummaryEntry>();

	public bool HasEntries
	{
		get
		{
			if (Ewis.Count <= 0 && Fdms.Count <= 0 && Prfs.Count <= 0)
			{
				return Ooss.Count > 0;
			}
			return true;
		}
	}

	public int TotalEwiInstances => totalEwiInstances.Value;

	public int TotalFdmInstances => totalFdmInstances.Value;

	public int TotalPrfInstances => totalPrfInstances.Value;

	public int TotalOosInstances => totalOosInstances.Value;

	public EwiSummary()
	{
		totalEwiInstances = new Lazy<int>(() => Ewis.Sum((EwiSummaryEntry e) => e.Instances));
		totalFdmInstances = new Lazy<int>(() => Fdms.Sum((EwiSummaryEntry e) => e.Instances));
		totalPrfInstances = new Lazy<int>(() => Prfs.Sum((EwiSummaryEntry e) => e.Instances));
		totalOosInstances = new Lazy<int>(() => Ooss.Sum((EwiSummaryEntry e) => e.Instances));
	}
}
