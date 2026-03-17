using Domain.Models;

namespace Infrastructure.Services;

public class PostService
{
    public List<Post> posts = [];
    public List<Post> GetPosts()
    {
        return posts;
    }

    public void AddPost(Post post)
    {
        posts.Add(post);
    }

    public void UpdatePost(Post post)
    {
        foreach (var item in posts)
        {
            if(item.Id == post.Id)
            {
                item.Title = post.Title;
                item.Description = post.Description;
                item.VoteAmount = post.VoteAmount;
                item.CreatedAt = post.CreatedAt;
            }
        }
    }

    public void Delete(int id)
    {
        posts.RemoveAll(p=> p.Id == id);
    }
}
