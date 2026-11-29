using MauiGallery.Core.Navigation;

namespace MauiGallery.Core.Tests;

public sealed class ItemRoutesTests
{
    [Theory]
    [InlineData("button")]
    [InlineData("shell-item-test")]
    [InlineData("navigation-page")]
    public void PushesOrdinaryItemsByTheirId(string itemId) => Assert.Equal(itemId, ItemRoutes.ForPush(itemId));

    [Theory]
    [InlineData("shell")]
    [InlineData("Shell")]
    public void PushesTheShellItemByAnAlias(string itemId)
    {
        var route = ItemRoutes.ForPush(itemId);

        Assert.NotEqual(ItemRoutes.ShellRouteHost, route, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain('/', route);
    }

    [Theory]
    [InlineData("shell")]
    [InlineData("button")]
    public void MapsThePushRouteBackToTheItem(string itemId) =>
        Assert.Equal(itemId, ItemRoutes.ToItemId(ItemRoutes.ForPush(itemId)));
}
