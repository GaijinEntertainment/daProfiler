using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Profiler.Data
{
	public enum Mode
	{
		OFF = 0x0,
		EVENTS         = (1 << 1),
		GPU            = (1 << 2),
		TAGS           = (1 << 3),
		SAMPLING       = (1 << 4),
		SAVE_SPIKES    = (1 << 5),
		PLATFORM_EVENTS    = (1 << 6),
		UNIQUE_EVENTS      = (1 << 7),
		CONTEXT_SWITCHES   = (1 << 8),
		EVENT_ALLOCS       = (1 << 9),
		EVENT_CACHE_MISSES = (1 << 10),
		CONTINUOUS         = (1 << 21),
	}
}
