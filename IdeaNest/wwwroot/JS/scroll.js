window.scrollPosts = (id, amount) => {
    const el = document.getElementById(id);
    el.scrollBy({ left: amount, behavior: "smooth" });
};
