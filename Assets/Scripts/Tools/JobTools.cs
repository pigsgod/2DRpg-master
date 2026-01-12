namespace XiaoBei.Tools {

    public class JobTools {



        /// <summary>
        /// 获取职业描述
        /// </summary>
        /// <param name="jobEnum"></param>
        /// <returns></returns>
        public static string GetDescription(JobEnum jobEnum) {
            switch (jobEnum) {
                case JobEnum.Archer:
                    return "弓箭手";
                case JobEnum.Warrior:
                    return "战士";
                case JobEnum.Mage:
                    return "魔法师";
                default:
                    return "未知职业";
            }
        }
    }

}