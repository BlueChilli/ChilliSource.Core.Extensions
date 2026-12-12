#region License

/*
Licensed to Blue Chilli Technology Pty Ltd and the contributors under the MIT License (the "License").
You may not use this file except in compliance with the License.
See the LICENSE file in the project root for more information.
*/

#endregion

using System;
using System.Linq;

namespace ChilliSource.Core.Extensions
{
	/// <summary>
	/// Bool extensions.
	/// </summary>
	public static class BoolExtensions
	{
		/// <summary>
		/// Converts the specified Boolean value to the equivalent 32-bit signed integer.
		/// </summary>
		/// <param name="value">The Boolean value to convert</param>
		/// <returns>The number 1 if value is true; otherwise, 0.</returns>
		public static int ToInt(this bool value)
		{
			return Convert.ToInt32(value);
		}

		/// <summary>
		/// Negates the specified Boolean value.
		/// </summary>
		public static bool Toggle(this bool value)
		{
			return !value;
		}

		/// <summary>
		/// Returns "Yes" for true and "No" for false.
		/// </summary>
		public static string AsYesOrNo(this bool value) => value ? "Yes" : "No";

		/// <summary>
		/// Returns the JavaScript literal "true" or "false".
		/// </summary>
		public static string AsJS(this bool value) => value ? "true" : "false";

		/// <summary>
		/// Returns "TRUE", "FALSE", or null when <paramref name="value"/> is null.
		/// </summary>
		public static string AsTrueFalse(this bool? value) => value == null ? null : value.Value ? "TRUE" : "FALSE";
	}
}
