namespace TeyvatEcho.Data
{
	/// <summary>
	/// 形态定义（M3 契约版只有 Key；M8 接真技能/属性时再扩）。
	/// </summary>
	public sealed class FormDefinition
	{
		/// <summary>形态 Key（与 FormRegistry 冻结表键一致）。</summary>
		public string Key { get; }

		public FormDefinition(string key)
		{
			Key = key;
		}
	}
}
