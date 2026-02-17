
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Text;

namespace FGO
{
	class OneTrait
	{
		public int traitId;
		public string traitName;

		public OneTrait(int id,string name)
		{
			this.traitId = id;
			this.traitName = name; 
		}
	}

    internal class Program
	{
		static Dictionary<int, OneTrait> allTraits = new();
		static Dictionary<int, OneTrait> allNotDisplayTraits = new();

		static (bool isSuccessed, string desc) GetTraits(int id)
		{
			if (true == allNotDisplayTraits.ContainsKey(id)) return (false, "");
			if (true == allTraits.ContainsKey(id))
			{
				return (true, allTraits[id].traitName);
			}

			throw new Exception("unknow trait id:"+id);
		}
		static void InitNotDisplayTraits()
		{
			defineTraint(5000, "可出战的从者");
			defineTraint(100100, "特殊的未知属性","有");

			return;
			void defineTraint(int id, string name, string prefix = "是")
			{
				allNotDisplayTraits.Add(id, new OneTrait(id, prefix + name));
			}
		}
		static void InitTraits()
		{
			InitNotDisplayTraits();

			defineTraint(1, "男性");
			defineTraint(2, "女性");

			defineTraint(100, "职阶是Saber","");

			defineTraint(201, "地","的属性是");
			defineTraint(300, "秩序","有属性");
			defineTraint(303, "善","有属性");

			defineTraint(405, "五星英灵");

			defineTraint(1000, "英灵");

			defineTraint(2001, "人形");
			defineTraint(2002, "龙", "有属性");
			defineTraint(2007, "阿尔托莉雅脸");
			defineTraint(2008, "未拥有特别星之力从者");
			defineTraint(2009, "骑乘技能", "有");
			defineTraint(2010, "亚瑟");
			defineTraint(2011, "拥有天或地之力的从者");
			defineTraint(2037, "拥有天或地之力的从者(除拟似从者、亚从者以外)");

			defineTraint(2075, "Saber职阶从者");

			defineTraint(2113, "王");

			defineTraint(2631, "人科从者");

			defineTraint(2780, "持有灵衣之人");
			defineTraint(2795, "圆桌骑士");
			defineTraint(2858, "标准从者");
			defineTraint(2883, "FSN中出场的从者");

			return;
			void defineTraint(int id,string name,string prefix = "是")
			{
				allTraits.Add(id, new OneTrait(id, prefix+name));
			}
		}

		static (bool isUserEffect,string effectDescribe) formatFuncValueDescribe(string val, JObject functionDetail)
		{
			if ("enemy" == (string)functionDetail["funcTargetTeam"]) return (false, "");

			int funcId = (int)functionDetail["funcId"];
			if (funcId == 152 || funcId == 120 || funcId == 248 || funcId == 13)
			{
				return (true,"+"+(int.Parse(val)/10)+"%");
			}

			if (funcId == 460)
			{
				return (true, "+" + (int.Parse(val)/100) + "%");
			}

			if (funcId == 476)
			{
				return (true, "获得" + (int.Parse(val)) + "个暴击星");
			}

			if(funcId == 20965)
			{
				if (1 == int.Parse(val)) return (true, "指令卡变更为Arts类型");
				if (2 == int.Parse(val)) return (true, "指令卡变更为Buster类型");
				if (3 == int.Parse(val)) return (true, "指令卡变更为Quick类型");

				throw new Exception("unknow 指令卡类型（20965）:" + int.Parse(val));
			}

			throw new Exception("unknow funcId:" + funcId);
		}
		static string baoJuCardColor(JObject baoju_details)
		{
			if (1 == (int)baoju_details["card"]) return "Arts卡";
			if (2 == (int)baoju_details["card"]) return "Buster卡";
			if (3 == (int)baoju_details["card"]) return "Quick卡";


			throw new Exception("unknow baoJuCardColor:" + baoju_details["card"]);
		}

		static StreamWriter resultWriter;
		static int resultWriter_onceFlushCount = 0;
		static void InitResultFile()
		{
			string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fgo_servant_details.txt");
			resultWriter = new StreamWriter(path: filePath, append: false, encoding: Encoding.UTF8);
		}

		static void AddResult(string text)
		{
			resultWriter.WriteLine(text);
			resultWriter_onceFlushCount++;

			if (resultWriter_onceFlushCount > 1000)
			{
				resultWriter.Flush();
				resultWriter_onceFlushCount = 0;
			}
			return;
		}

		static void NoMoreResult()
		{
			resultWriter.Flush();
			resultWriter.Close();
		}
        static void Main(string[] args)
        {
			InitTraits();

			string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.json");
			//AddResult(jsonPath);
			string jsonContent = File.ReadAllText(jsonPath);
			InitResultFile();

			JArray jsonArray = JArray.Parse(jsonContent);

			AddResult("从者就是英灵");
			AddResult("计算时，从者的技能与宝具效果默认用最后一次加强后的效果");
			AddResult("计算时，从者的等级默认为初始最大等级");
			AddResult("计算时，从者的技能默认等级为10");
			AddResult("计算时，从者的宝具默认等级为1，OC为1");

			for (int i=0;i< jsonArray.Count;i++)
			{
				JObject item = (JObject)jsonArray[i];
				int itemID = (int)item["collectionNo"];
				string originalName = (string)item["originalName"];
				string className = (string)item["className"];
				int rarity = (int)item["rarity"];
				string gender = (string)item["gender"];
				int lvMax = (int)item["lvMax"];
				int atkBase = (int)item["atkBase"];
				int atkMax = (int)item["atkMax"];
				int hpBase = (int)item["hpBase"];
				int hpMax = (int)item["hpMax"];
				JArray traits = (JArray)item["traits"];//特性列表，每个包含 `id` 和 `name`，用于技能/宝具判定（如「龙」「女性」等）
				JArray cards = (JArray)item["cards"];// （数字：1=Arts, 2=Buster, 3=Quick, 实际此处为五张卡，例如 `["3","1","1","2","2"]` 表示 Q A A B B） |
				JArray atkList = (JArray)item["atkGrowth"];//每级对应的攻击（数组长度对应最大等级+？通常包括所有等级）
				JArray hpList = (JArray)item["hpGrowth"];//每级对应的HP数值（数组长度对应最大等级+？通常包括所有等级）
				JArray skills = (JArray)item["skills"];// 技能列表，用num表示在哪个技能格中，位于后面的相同位置的技能表示强化后的效果; function[0]["svals"]中对应每一级技能的效果，rate是成功率，turn是持续几个回合，Count是影响人数，Value的实际意义根据技能描述变化
													   // 例如按比例变化通常为千分比，即90对应千分之90，百分之9
													   // function是指skill有几种效果就会有几个function，每个效果有自己的svals，可以根据funcId来确定其value的实际意义
				JArray noblePhantasms = (JArray)item["noblePhantasms"];//宝具相关,用num来决定是哪个宝具，有些servant有多个可切换的宝具，有相同num时表示是强化前后的宝具效果
																	   // function是指skill有几种效果就会有几个function，每个效果有自己的svals，可以根据funcId来确定其value的实际意义；
																	   // svalsX中的X是指不同OC等级下的效果，若x=1则省略掉
																	   // svals中每一项对应不同宝具等级下的效果
																	   // card是卡色，1=Arts, 2=Buster, 3=Quick


				string desc_prefix = "" + className + "职阶下的" + originalName;
				AddResult(desc_prefix + "是" + rarity + "星");
				for(int traitIdx = 0;traitIdx< traits.Count; traitIdx++)
				{
					var traitInfo = GetTraits((int)traits[traitIdx]["id"]);
					if (true == traitInfo.isSuccessed) AddResult(desc_prefix + traitInfo.desc);
				}

				for(int levelIdx=0; levelIdx < atkList.Count;levelIdx++)
				{
					if(levelIdx != lvMax-1)AddResult(desc_prefix + "在等级是" + (levelIdx + 1) + "时攻击力是" + atkList[levelIdx] + "，HP是" + hpList[levelIdx]);
					else AddResult(desc_prefix + "在等级是" + (levelIdx + 1) + "时（初始最大等级）攻击力是" + atkList[levelIdx] + "，HP是" + hpList[levelIdx]);
				}

				{
					Dictionary<int,int> skill_num = new();
					for (int skillIdx = 0; skillIdx < skills.Count; skillIdx++)
					{
						JObject skill_detail = (JObject)skills[skillIdx];
						int num = (int)skill_detail["num"];

						bool isEnhanced = skill_num.ContainsKey(num);
						int skill_upgrade_count = 0;
						if (true == isEnhanced)
						{
							skill_upgrade_count = skill_num[num];

							skill_num[num]++;
							skill_upgrade_count++;
						}else
						{
							skill_num.Add(num, 0);
						}


						JArray skill_effects = (JArray)skill_detail["functions"];
						string skill_desc = (string)skill_detail["unmodifiedDetail"];
						if (false == isEnhanced) AddResult(desc_prefix + "的第" + (num) + "个技能是" + skill_detail["originalName"] + "，效果是" + skill_desc);
						if (true == isEnhanced) AddResult(desc_prefix + "的第" + (num) + "个技能是" + skill_detail["originalName"] + "(在第" + skill_upgrade_count + "次加强后)效果是" + skill_desc);

						for (int skill_level_idx = 0; skill_level_idx < 10; skill_level_idx++)
						{
							string skill_effects_desc_inLevel = "(";
							for (int skillEffectIdx = 0; skillEffectIdx < skill_effects.Count; skillEffectIdx++)
							{
								var skill_effect_detail = (JObject)skill_effects[skillEffectIdx];
								var skill_effect_detail_svals = (JArray)skill_effect_detail["svals"];
								var skill_effect_detail_svals_level = (JObject)skill_effect_detail_svals[skill_level_idx];
								var format_result = formatFuncValueDescribe((string)skill_effect_detail_svals_level["Value"], skill_effect_detail);
								if(true == format_result.isUserEffect)
								{
									skill_effects_desc_inLevel += format_result.effectDescribe;
									skill_effects_desc_inLevel += ",";
								}
							}
							skill_effects_desc_inLevel = skill_effects_desc_inLevel.Substring(0, skill_effects_desc_inLevel.Length - 1);
							skill_effects_desc_inLevel += ")";

							if (false == isEnhanced) AddResult(desc_prefix + "的第" + (num) + "个技能" + skill_detail["originalName"] + "在技能等级为" + (skill_level_idx+1)+"时，其效果值为"+ skill_effects_desc_inLevel);
							if (true == isEnhanced) AddResult(desc_prefix + "的第" + (num) + "个技能" + skill_detail["originalName"] + "(第" + skill_upgrade_count + "次加强后)在技能等级为" + (skill_level_idx + 1) + "时，其效果值为" + skill_effects_desc_inLevel);
						}
					}
				}

				{
					Dictionary<int, int> baojuEnhanced = new();
					for(int baoju_idx = 0;baoju_idx < noblePhantasms.Count;baoju_idx++)
					{
						var baoju_details = (JObject)noblePhantasms[baoju_idx];
						int baoju_num = (int)baoju_details["num"];

						bool isEnhanced = baojuEnhanced.ContainsKey(baoju_num);
						int enhancedCount = 0;
						if(true == isEnhanced)
						{
							enhancedCount = baojuEnhanced[baoju_num];

							baojuEnhanced[baoju_num]++;
							enhancedCount++;
						}else
						{
							baojuEnhanced.Add(baoju_num, 0);
						}

						if(false == isEnhanced)
						{
							AddResult(desc_prefix + "的第" + (baoju_num) + "个宝具是("+ baoJuCardColor (baoju_details)+ "宝具)" + baoju_details["originalName"] + "，其效果为：" + baoju_details["unmodifiedDetail"]);

							var baoju_effects_detail = (JArray)baoju_details["functions"];

							for(int oc_count=1;oc_count<=5;oc_count++)
							{
								for(int baoju_level_count=1;baoju_level_count <= 5;baoju_level_count++)
								{
									var oc_item_name = "svals" + oc_count;
									if (1 == oc_count) oc_item_name = "svals";

									var baoju_effects_descr = "在"+ oc_count + "OC,宝具等级为"+baoju_level_count+"时，效果值分别为：";
									for (int baoju_effects_idx = 0; baoju_effects_idx < baoju_effects_detail.Count; baoju_effects_idx++)
									{
										var baoju_one_effect = (JObject)baoju_effects_detail[baoju_effects_idx];
										var baoju_one_effect_oc = (JArray)baoju_one_effect[oc_item_name];
										var baoju_one_effect_oc_level = (JObject)baoju_one_effect_oc[baoju_level_count - 1];
										var baoju_one_effect_oc_level_val = (string)baoju_one_effect_oc_level["Value"];

										var format_result = formatFuncValueDescribe(baoju_one_effect_oc_level_val, baoju_one_effect);
										if(true == format_result.isUserEffect)
										{
											baoju_effects_descr += format_result.effectDescribe;
											baoju_effects_descr += ",";
										}
									}

									baoju_effects_descr = baoju_effects_descr.Substring(0, baoju_effects_descr.Length - 1);

									AddResult(desc_prefix + "的第" + (baoju_num) + "个宝具" + baoju_details["originalName"] + baoju_effects_descr);
								}
							}
						}
						else
						{
							AddResult(desc_prefix + "的第" + (baoju_num) + "个宝具是(" + baoJuCardColor(baoju_details) + "宝具)" + baoju_details["originalName"] + "，（在第"+ enhancedCount + "次加强后）其效果为：" + baoju_details["unmodifiedDetail"]);

							var baoju_effects_detail = (JArray)baoju_details["functions"];

							for (int oc_count = 1; oc_count <= 5; oc_count++)
							{
								for (int baoju_level_count = 1; baoju_level_count <= 5; baoju_level_count++)
								{
									var oc_item_name = "svals" + oc_count;
									if (1 == oc_count) oc_item_name = "svals";

									var baoju_effects_descr = "在" + oc_count + "OC,宝具等级为" + baoju_level_count + "时，效果值分别为：";
									for (int baoju_effects_idx = 0; baoju_effects_idx < baoju_effects_detail.Count; baoju_effects_idx++)
									{
										var baoju_one_effect = (JObject)baoju_effects_detail[baoju_effects_idx];
										var baoju_one_effect_oc = (JArray)baoju_one_effect[oc_item_name];
										var baoju_one_effect_oc_level = (JObject)baoju_one_effect_oc[baoju_level_count - 1];
										var baoju_one_effect_oc_level_val = (string)baoju_one_effect_oc_level["Value"];

										var format_result = formatFuncValueDescribe(baoju_one_effect_oc_level_val, baoju_one_effect);
										if (true == format_result.isUserEffect)
										{
											baoju_effects_descr += format_result.effectDescribe;
											baoju_effects_descr += ",";
										}
									}

									baoju_effects_descr = baoju_effects_descr.Substring(0, baoju_effects_descr.Length - 1);

									AddResult(desc_prefix + "的第" + (baoju_num) + "个宝具" + baoju_details["originalName"] + "（在第"+ enhancedCount + "次加强后）" + baoju_effects_descr);
								}
							}
						}
					}
				}

				if (0 == i) break;
			}

			NoMoreResult();
		}
	}
}
