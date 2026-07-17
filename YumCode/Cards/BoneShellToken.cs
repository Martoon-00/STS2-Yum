using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Yum.YumCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class BoneShellToken() : CastTokenCardModel<MarrowGuard>(2)
{
}
