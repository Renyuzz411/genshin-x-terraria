using System.Collections.Generic;

namespace TeyvatEcho.Data
{
	/// <summary>
	/// 形态注册表（M3 冻结 5 键，勿改拼写；M8 接真技能时仍以此为唯一入口）。
	/// </summary>
	public static class FormRegistry
	{
		private static readonly Dictionary<string, FormDefinition> Forms = new Dictionary<string, FormDefinition>
		{
			["traveler_aether"] = new FormDefinition("traveler_aether"),
			["traveler_lumine"] = new FormDefinition("traveler_lumine"),
			["hutao"] = new FormDefinition("hutao"),
			["ganyu"] = new FormDefinition("ganyu"),
			["furina"] = new FormDefinition("furina"),
		};

		/// <summary>按 Key 查形态定义；null/空/不在表里都安全返回 false。</summary>
		public static bool TryGet(string key, out FormDefinition def)
		{
			def = null;
			if (string.IsNullOrEmpty(key)) {
				return false;
			}
			return Forms.TryGetValue(key, out def);
		}

		/// <summary>是否为旅行者形态 Key（空/荧）。</summary>
		public static bool IsTraveler(string key)
		{
			return key == "traveler_aether" || key == "traveler_lumine";
		}

		/// <summary>命座存档 Key：空/荧共用旅行者（traveler），其余角色 = 形态 Key 本身。</summary>
		public static string ConstellationKey(string formKey)
		{
			if (IsTraveler(formKey)) {
				return "traveler";
			}
			return formKey ?? "";
		}
	}
}
