window.registerScrollProgress = (dotNetObj) => {
    window.addEventListener("scroll", () => {
        const scrollTop = window.scrollY;
        const docHeight = document.documentElement.scrollHeight - window.innerHeight;
        const scrolled = (scrollTop / docHeight) * 100;
        dotNetObj.invokeMethodAsync("UpdateScrollProgress", scrolled);
    });
};
