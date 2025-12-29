
function buildLinks(currentPage, start, end, innerContent) {
    var html="";
    for (var i = start; i <= end; i++) {
        var page = '<span class='+((i === currentPage) ? "current" : "")+">";
        page += ((i === currentPage) ? i : "<a href='#' tag=" + i + ">" + (innerContent === null ? i : innerContent) + "</a>") + "</span>";
        html += page;
    }

    return html;
}


function pageLinks(TotalPages, CurrentPage) {
    //table footer (for paging content)
    var $table = $('<table/>').addClass('table table-responsive table-striped table-bordered');
    //var tatalPage = parseInt(data.TotalPage);
    var $footer = $('<tr/>');
    var $footerTD = $('<td/>').addClass('footerContent');

    var maxPages = 5;
    var blockSize = 3;
    var extendSize = 2;
    var extendSize2 = 1;

    if (TotalPages <= maxPages) {
        $footerTD.append(buildLinks(CurrentPage, 1, TotalPages, null))
        $footer.append($footerTD);
        return $table.append($footer);;
    }

    var pagesAfter = TotalPages - CurrentPage; // Number of pages after current
    var pagesBefore = CurrentPage - 1; // Number of pages before current

    if (pagesAfter <= extendSize) {
        $footerTD.append(buildLinks(CurrentPage, 1, 1, null)) // Show 1st page
        $footer.append($footerTD);

        var pageSubset = TotalPages - maxPages - 1 > 1 ? TotalPages - maxPages - 1 : 2;
        $footerTD.append(buildLinks(CurrentPage, pageSubset, pageSubset, '...')) // Show page subset (...)
        $footer.append($footerTD);

        $footerTD.append(buildLinks(CurrentPage, TotalPages - maxPages + extendSize2, TotalPages, null)) // Show last pages
        $footer.append($footerTD);

        return $table.append($footer); // Exit
    }

    if (pagesBefore <= extendSize) {
        $footerTD.append(buildLinks(CurrentPage, 1, maxPages - 2, null)) // Show 1st pages
        $footer.append($footerTD);

        var pageSubset = maxPages + 2 < TotalPages ? maxPages + 2 : TotalPages - 1;
        $footerTD.append(buildLinks(CurrentPage, pageSubset, pageSubset, '...')) // Show page subset (...)
        $footer.append($footerTD);

        $footerTD.append(buildLinks(CurrentPage, TotalPages, TotalPages, null)) // Show last page
        $footer.append($footerTD);

        return $table.append($footer); // Exit

    }

    if (pagesAfter > extendSize) {
        $footerTD.append(buildLinks(CurrentPage, 1, 1, null)) // Show 1st pages
        $footer.append($footerTD);

        var pageSubset1 = CurrentPage - blockSize > 1 ? CurrentPage - blockSize : 2;
        var pageSubset2 = CurrentPage + blockSize < TotalPages ? CurrentPage + blockSize : TotalPages - 1;

        $footerTD.append(buildLinks(CurrentPage, pageSubset1, pageSubset1, pageSubset1 == CurrentPage - extendSize ? null : '...')) // Show 1st page subset (...)
        $footer.append($footerTD);

        $footerTD.append(buildLinks(CurrentPage, CurrentPage - extendSize2, CurrentPage + extendSize2, null)) // Show middle pages
        $footer.append($footerTD);
        // Show 2nd page subset (...)
        // only show ... if page is contigous to the previous one.
        $footerTD.append(buildLinks(CurrentPage, pageSubset2, pageSubset2, pageSubset2 == CurrentPage + extendSize ? null : '...'))
        $footer.append($footerTD);

        $footerTD.append(buildLinks(CurrentPage, TotalPages, TotalPages, null)) // Show last page
        $footer.append($footerTD);

        return $table.append($footer); // Exit

    }
    return $table.append($footer);
}




//function pageLinks(TotalPages,CurrentPage)
//{
//    //table footer (for paging content)
//    var $table = $('<table/>').addClass('table table-responsive table-striped table-bordered');
//    //var tatalPage = parseInt(data.TotalPage);
//    var $footer = $('<tr/>');
//    var $footerTD = $('<td/>').addClass('footerContent');

//    var maxPages = 11;

//    if (TotalPages <= maxPages)
//    {
//        $footerTD.append(buildLinks(CurrentPage, 1, TotalPages, null))
//        $footer.append($footerTD);
//        return $table.append($footer);;
//    }

//    var pagesAfter = TotalPages -CurrentPage; // Number of pages after current
//    var pagesBefore = CurrentPage - 1; // Number of pages before current

//    if (pagesAfter <= 4)
//    {
//        $footerTD.append(buildLinks(CurrentPage,1, 1, null)) // Show 1st page
//        $footer.append($footerTD);

//        var pageSubset =TotalPages - maxPages - 1 > 1 ? TotalPages - maxPages - 1 : 2;
//        $footerTD.append(buildLinks(CurrentPage, pageSubset, pageSubset, '...')) // Show page subset (...)
//        $footer.append($footerTD);

//        $footerTD.append(buildLinks(CurrentPage,TotalPages - maxPages + 3, TotalPages, null)) // Show last pages
//        $footer.append($footerTD);

//        return $table.append($footer); // Exit
//    }

//    if (pagesBefore <= 4)
//    {
//        $footerTD.append(buildLinks(CurrentPage,1, maxPages - 2, null)) // Show 1st pages
//        $footer.append($footerTD);

//        var pageSubset = maxPages + 2 < TotalPages ? maxPages + 2 : TotalPages - 1;
//        $footerTD.append(buildLinks(CurrentPage, pageSubset, pageSubset, '...')) // Show page subset (...)
//        $footer.append($footerTD);

//        $footerTD.append(buildLinks(CurrentPage,TotalPages, TotalPages, null)) // Show last page
//        $footer.append($footerTD);

//        return $table.append($footer); // Exit

//    }

//    if (pagesAfter > 4)
//    {
//        $footerTD.append(buildLinks(CurrentPage,1, 1, null)) // Show 1st pages
//        $footer.append($footerTD);

//        var pageSubset1 = CurrentPage - 7 > 1 ? CurrentPage - 7 : 2;
//        var pageSubset2 = CurrentPage + 7 < TotalPages ? CurrentPage + 7 : TotalPages - 1;

//        $footerTD.append(buildLinks(CurrentPage,pageSubset1, pageSubset1, pageSubset1 == CurrentPage - 4 ? null : '...')) // Show 1st page subset (...)
//        $footer.append($footerTD);

//        $footerTD.append(buildLinks(CurrentPage,CurrentPage - 3, CurrentPage + 3, null)) // Show middle pages
//        $footer.append($footerTD);
//        // Show 2nd page subset (...)
//        // only show ... if page is contigous to the previous one.
//        $footerTD.append(buildLinks(CurrentPage, pageSubset2, pageSubset2, pageSubset2 == CurrentPage + 4 ? null : '...'))
//        $footer.append($footerTD);

//        $footerTD.append(buildLinks(CurrentPage,TotalPages, TotalPages, null)) // Show last page
//        $footer.append($footerTD);

//        return $table.append($footer); // Exit

//    }
//    return $table.append($footer);
//}
