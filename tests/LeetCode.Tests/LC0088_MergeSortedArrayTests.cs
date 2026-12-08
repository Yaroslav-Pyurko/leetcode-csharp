namespace LeetCode.Tests;

public class LC0088_MergeSortedArrayTests
{
    [Theory]
    [InlineData(
        new int[] { 1, 2, 3, 0, 0, 0 },
        3,
        new int[] { 2, 5, 6 },
        3,
        new int[] { 1, 2, 2, 3, 5, 6 })]
    [InlineData(
        new int[] { 1 },
        1,
        new int[] { },
        0,
        new int[] { 1 })]
    [InlineData(
        new int[] { 0 },
        0,
        new int[] { 1 },
        1,
        new int[] { 1 })]
    [InlineData(
        new int[] { 1, 2, 3, 0, 0, 0 },
        3,
        new int[] { 4, 5, 6 },
        3,
        new int[] { 1, 2, 3, 4, 5, 6 })]
    [InlineData(
        new int[] { 1, 2, 3, 0, 0, 0 },
        3,
        new int[] { 3, 4, 5 },
        3,
        new int[] { 1, 2, 3, 3, 4, 5 })]
    [InlineData(
        new int[] { 5, 6, 0, 0, 0 },
        2,
        new int[] { 1, 2, 3 },
        3,
        new int[] { 1, 2, 3, 5, 6 })]
    [InlineData(
        new int[] { 4, 5, 6, 7, 0 },
        4,
        new int[] { 1 },
        1,
        new int[] { 1, 4, 5, 6, 7 })]
    [InlineData(
        new int[] { 4, 5, 6, 0, 0, 0 },
        3,
        new int[] { 1, 2, 4 },
        3,
        new int[] { 1, 2, 4, 4, 5, 6 })]
    [InlineData(
        new int[] { 2, 4, 0, 0, 0 },
        2,
        new int[] { 1, 3, 5 },
        3,
        new int[] { 1, 2, 3, 4, 5 })]
    public void Merge_ReturnsExpectedResult(int[] nums1, int m, int[] nums2, int n, int[] expected)
    {
        var solution = new LC0088_MergeSortedArray();

        solution.Merge(nums1, m, nums2, n);
        var actual = nums1;

        Assert.Equal(expected, actual);
    }
}
