let IDCountDown;
let CheckPage = 1;
$(document).ready(function () {
    var divsToHide = document.getElementsByClassName("not-print"); //divsToHide is an array
    for (var i = 0; i < divsToHide.length; i++) {
        divsToHide[i].style.display = "none";
    }
});
function Next() {
    let pageNow = document.getElementById("PageNow").value;
    if (pageNow < numPages) {
        pageNow++;
        document.getElementById("PageNow").value = pageNow;
        BeforePerform(pageNow);
    }
}
function Previous() {
    let pageNow = document.getElementById("PageNow").value;
    if (pageNow > 1) {
        pageNow--;
        document.getElementById("PageNow").value = pageNow;
        BeforePerform(pageNow);
    }
}

function ChangePage() {
    let pageNow = document.getElementById("PageNow").value;
    if (pageNow >= 1 && pageNow <= numPages) {
        BeforePerform(pageNow);
    }
    else {
        document.getElementById("PageNow").value = CheckPage;
        ShowPage(CheckPage, 1);
    }
}
function BeforePerform(pageNow) {
    document.getElementById("Next").style.display = "none";
    document.getElementById("Previous").style.display = "none";
    document.getElementById("NextTimeDown").style.display = "block";
    ShowPage(pageNow, 1);
    CountDown();
    zoomC = 1;
}
function CountDown() {
    timeout = timeout - 1;
    document.getElementById("NextTimeDown").innerHTML =  timeout + "s";
    if (timeout <= 0) {
        timeout = document.getElementById("timeout").value;
        document.getElementById("Next").style.display = "block";
        document.getElementById("Previous").style.display = "block";
        document.getElementById("NextTimeDown").style.display = "none";
        while (IDCountDown--) {
            window.clearTimeout(IDCountDown); // will do nothing if no timeout with id is present
        }
    }
    else {
        IDCountDown = setTimeout(CountDown, 1000);
    }
}

function handlePages(page) {
    ListPage.push(page);
    currPage++;
    if (thePDF !== null && currPage <= numPages) {
        thePDF.getPage(currPage).then(handlePages);
    }
    else {
        document.getElementById("Loading").style.display = "none";
        ShowPage(1, 1);
        document.getElementById("playercontrol").style.display = "block";
        document.getElementById("numPage").innerHTML = "/" + numPages;
        if (timeout > 0) {
            document.getElementById("Next").style.display = "none";
            document.getElementById("Previous").style.display = "none";
            document.getElementById("NextTimeDown").style.display = "block";
            CountDown();
        }
        else {
            document.getElementById("Next").style.display = "block";
            document.getElementById("Previous").style.display = "block";
            document.getElementById("NextTimeDown").style.display = "none";
        }
    }
    return complete = page.pageIndex + 1;
}

function ShowPage(IDPage, zoom) {
    var removediv = document.getElementsByClassName("PDFPage"); //divsToHide is an array
    for (var i = 0; i < removediv.length; i++) {
        removediv[i].parentNode.removeChild(removediv[i]);
    }
    CheckPage = IDPage;
    PageNum = IDPage - 1;
    var page = ListPage[PageNum];
    var canvas = document.createElement("canvas");
    canvas.id = "Page" + IDPage;
    canvas.style.display = "none";
    canvas.style.margin = "auto";
    canvas.height = h;
    var viewport = page.getViewport(canvas.height / page.getViewport(1).height);
    var a = viewport.height / viewport.width;
    var w = h / a;
    canvas.width = w;

    if (w >= window.innerWidth * 0.9 || w > h) {
        w = window.innerWidth * 0.9;
        h = w * a;
    }
    canvas.height = h * zoom;
    canvas.width = w * zoom;

    viewport = page.getViewport(canvas.height / page.getViewport(1).height);
    document.getElementById("playercontrol").style.width = w + "px";
    //We'll create a canvas for each page to draw it on

    var context = canvas.getContext('2d', { willReadFrequently: true });
    const div = document.createElement("div");
    div.className = "col-12 PDFPage";
    div.id = "div" + IDPage;
    div.style.width = window.innerWidth * 0.9;
    //Draw it on the canvas
    page.render({ canvasContext: context, viewport: viewport });

    //Add it to the web page
    document.getElementById("pageContainer").appendChild(div);
    document.getElementById("div" + IDPage).appendChild(canvas);
    document.getElementById("Page" + IDPage).style.display = "block"
    //Move to next page
    Rotate(0);
}

function ZoomIn1(type) {
    let pageNow = document.getElementById("PageNow").value;

    if (type == 1) {
        if (zoomC <= zoomC * 5) {
            zoomC += stepZoom;
        }
    }
    else {
        if (zoomC > stepZoom) {
            zoomC -= stepZoom;
        }
    }
    ShowPage(pageNow, zoomC);

}

function Rotate(type) {
    var IDPage = document.getElementById("PageNow").value;
    if (type == -1) {
        degDF -= 90;
    }
    else if (type == 1) {
        degDF += 90;
    }
    var div = document.getElementById('Page' + IDPage);
    div.style.webkitTransform = 'rotate(' + degDF + 'deg)';
    div.style.mozTransform = 'rotate(' + degDF + 'deg)';
    div.style.msTransform = 'rotate(' + degDF + 'deg)';
    div.style.oTransform = 'rotate(' + degDF + 'deg)';
    div.style.transform = 'rotate(' + degDF + 'deg)';
}
