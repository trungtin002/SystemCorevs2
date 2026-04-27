var pdfData = window.atob($('#pdfBase64').val());
var offsetY = 7;
var currPage = 1; //Pages are 1-based not 0-based
var numPages = 0;
var thePDF = null;
var w = window.innerWidth * 0.8;
'use strict';
pdfjsLib.GlobalWorkerOptions.workerSrc =
    'https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.10.377/pdf.worker.js';
var loadingTask = pdfjsLib.getDocument({ data: pdfData });
loadingTask.promise.then(function (pdf) {
    //Set PDFJS global object (so we can easily access in our page functions
    thePDF = pdf;
    //How many pages it has
    numPages = pdf.numPages;
    pdf.getPage(1).then(handlePages);
});
function handlePages(page) {
    //This gives us the page's dimensions at full scale
    var canvas = document.createElement("canvas");
    canvas.width = w;
    var viewport = page.getViewport(canvas.width / page.getViewport(1).width);
    var a = viewport.height / viewport.width;
    var h = w * a;
    //We'll create a canvas for each page to draw it on
    var context = canvas.getContext('2d', { willReadFrequently: true });
    canvas.height = h;
    //Draw it on the canvas
    page.render({ canvasContext: context, viewport: viewport });
    //Add it to the web page
    document.getElementById("pageContainer").appendChild(canvas);
    //Move to next page
    currPage++;
    if (thePDF !== null && currPage <= numPages) {
        thePDF.getPage(currPage).then(handlePages);
    }
    return complete = page.pageIndex + 1;
}
// enable draggables to be dropped into this
interact('.dropzone').dropzone({
    // only accept elements matching this CSS selector
    accept: '.drag-drop',
    // Require a 100% element overlap for a drop to be possible
    overlap: 1,
    // listen for drop related events:
    ondropactivate: function (event) {
        // add active dropzone feedback
        event.target.classList.add('drop-active');
    },
    ondragenter: function (event) {
        var draggableElement = event.relatedTarget,
            dropzoneElement = event.target;
        // feedback the possibility of a drop
        dropzoneElement.classList.add('drop-target');
        draggableElement.classList.add('can-drop');
        draggableElement.classList.remove('dropped-out');
        //draggableElement.textContent = 'Dragged in';
    },
    ondragleave: function (event) {
        // remove the drop feedback style
        event.target.classList.remove('drop-target');
        event.relatedTarget.classList.remove('can-drop');
        event.relatedTarget.classList.add('dropped-out');
        //event.relatedTarget.textContent = 'Dragged out';
    },
    ondrop: function (event) {
        //event.relatedTarget.textContent = 'Dropped';
    },
    ondropdeactivate: function (event) {
        // remove active dropzone feedback
        event.target.classList.remove('drop-active');
        event.target.classList.remove('drop-target');
    }
});
interact('.drag-drop')
    .draggable({
        inertia: true,
        restrict: {
            restriction: "#selectorContainer",
            endOnly: true,
            elementRect: { top: 0, left: 0, bottom: 1, right: 1 }
        },
        autoScroll: true,
        onmove: dragMoveListener,
    });
window.dragMoveListener = dragMoveListener;