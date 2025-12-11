using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Interface
{
	internal interface IPartical
	{
		internal protected float[] color { get; set; }
		internal protected string mass { get; set; }
		internal protected float[] velocity { get; set; }
		internal protected float[] acceleration { get; set; } 
		internal protected float[] forces { get; set; }
	}
	internal interface ICoordinateSystem
	{
		internal protected float[] position { get; set; }
	}
}
