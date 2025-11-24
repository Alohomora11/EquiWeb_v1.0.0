//====================================================================================================================
//Classes   :Helper Functions and Variables
//Abstract  :Functions and Varibles used for Classes
//====================================================================================================================
//====================================================================================================================
//Method    :GetCallerFunc
//Author    :Bucky Hunt
//Abstract  :Gets the name of the Caller Function/Accessor for Routing
//====================================================================================================================
export function GetCallerFunc()
{
    var stack = new Error().stack.match(/(at get |at )(\S+)/g)[1];

    return stack.includes('.') ? stack.slice(stack.lastIndexOf('.') + 1) : stack.slice(stack.lastIndexOf(' ') + 1);
}

//====================================================================================================================
//Method    :nameof
//Author    :Bucky Hunt
//Abstract  :Gets the name of parameter when passed as expression
//====================================================================================================================
export function nameof(f)
{
    var str     = (f).toString();
    var name    = ((s) => s.slice(s.lastIndexOf('.') + 1))(str);

    if(name.includes(" "))
    {
        name = ((s) => s.slice(s.lastIndexOf(' ') + 1))(str);
    }

    return name;
}
//export const nameof = (f) => (f).toString().replace(/[ |#|\(\)=>]/g, '').split('.').pop();

//====================================================================================================================
//Method    :Get
//Author    :Bucky Hunt
//Abstract  :Get Array of Requests to the Server Controller 
//====================================================================================================================
export const Get = async function (url, callBack, args)
{
    try
    {
        if (typeof url == 'string' || url instanceof String)
        {
             const data = await fetch(url);
             const result = await data.json();
             if(!callBack)
             {
                return result;
             }
             else
             {
                callBack(result, args)
             }
        }
        else if (Array.isArray(url))
        {
            const data = await Promise.all(url.map(url => fetch(url)));
            const results = await Promise.all(data.map(data => data.json()))
            if(!callBack)
            {
                return results;
            }
            else
            {
                callBack(results, args)
            }
        }
    }
    catch(error)
    {
        console.log(error);
    }
}

//====================================================================================================================
//Method    :Post
//Author    :Bucky Hunt
//Abstract  :Post request to the server controller for adding or validating data
//====================================================================================================================
export const Post = async function(url, postObj, callBack, args)
{
    try
    {
        const response = await fetch(url,
        {
            method: "POST",
            headers: {
                "X-Timestamp": new Date().getTime(),
                "Content-Type": "application/json; charset=utf-8",
            },
            body: postObj ? JSON.stringify(postObj) : null,
        });

        callBack && callBack(args);
        return response;      
    }
    catch(error)
    {
        console.log(error);
    }

}

//====================================================================================================================
//Method    :Put //Temp
//Author    :Bucky Hunt
//Abstract  :Put request to the server controller for adding or validating data
//====================================================================================================================
export const Put = async function(url, putObj, callBack, args)
{
    try
    {
        const response = await fetch(url,
        {
            method: "PUT",
            headers: {
                "X-Timestamp": new Date().getTime(),
                "Content-Type": "application/json; charset=utf-8",
            },
            body: putObj ? JSON.stringify(putObj) : null,
        });

        callBack && callBack(args);

        var result = await response.json();

        return result;      
    }
    catch(error)
    {
        console.log(error);
    }
}

//====================================================================================================================
//Method    :Delete
//Author    :Bucky Hunt
//Abstract  :Delete request to the server for deleting or validating data
//====================================================================================================================
export const Delete = async function (url, callBack, args, deleteObj)
{
    try
    {
        const response =  await fetch(url,
        {
            method: 'DELETE',
            headers: {
                "X-Timestamp": new Date().getTime(),
                "Content-Type": "application/json; charset=utf-8",
            },
            body: deleteObj ? JSON.stringify(deleteObj) : null,
        });
        callBack && callBack(args);
        return response;    
    }
    catch(error)
    {
        console.log(error)
    }
}

//====================================================================================================================
//Method    :GetUrlParameter
//Author    :Altered Simplicity Code
//Abstract  :Function used to get LabBook specific parameters in URL
//====================================================================================================================
export const GetUrlParameter = function (paramName) {
    var query, vars, i, pair;
    query = window.location.search.substring(1);
    vars = query.split('&');
    for (i = 0; i < vars.length; i++)
    {
        pair = vars[i].split('=');
        if (pair[0] === paramName)
        {
            return pair[1];
        }
    }
    return (null);
}

//====================================================================================================================
//Method    :FormatDigits
//Author    :Altered Simplicity Code
//Abstract  :Function used to format digits to defined length
//====================================================================================================================
export const FormatDigits = function (n, places, suppresszero) {
    var result;

    if (typeof places === 'undefined') {
        places = 2;
    }

    var floatN = parseFloat(n);

    if (suppresszero === true && floatN === 0) {
        result = '';
    }
    else {
        result = floatN.toFixed(places);
    }

    return result;
}

//====================================================================================================================
//Method    :FormatDate
//Author    :Altered Simplicity Code
//Abstract  :Function used to format DateTime
//====================================================================================================================
export const FormatDate = function (dateStr, includeNBSP, includeTime, noSpanPlease, format) {

    var result, sec, mn, hr, dateObj, amOrPm, datePart;

    if (dateStr === "0001-01-01T00:00:00") {
        return "";
    }

    format = (format === undefined) ? 'M d, yy' : format;

    if (includeTime === undefined) {
        includeTime = true;
    }

    dateObj = new Date(dateStr);
    datePart = jQuery.datepicker.formatDate(format, dateObj);
    if (includeTime) {
        hr = dateObj.getHours();
        amOrPm = 'AM';
        if (hr < 10) {
            hr = '0' + hr;
        } else if (hr >= 12) {
            if (hr !== 12) {
                hr = hr - 12;
            }

            if (hr < 10) {
                hr = '0' + hr;
            }
            amOrPm = 'PM';
        }
        mn = dateObj.getMinutes();
        if (mn < 10) {
            mn = '0' + mn;
        }

        sec = dateObj.getSeconds();
        if (sec < 10) {
            sec = '0' + sec;
        }

        datePart += ' ' + hr + ':' + mn + ':' + sec + ' ' + amOrPm;

        if (includeNBSP) {
            datePart = datePart.replace(/ /g, '&nbsp;');
        }
        if (noSpanPlease) {
            result = datePart;
        } else {
            result = '<span style="cursor:pointer;" title="Time is local to your computer\'s settings">';
            result += datePart;
            result += '<span>';
        }
    } else {
        if (includeNBSP) {
            datePart = datePart.replace(/ /g, '&nbsp;');
        }
        result = datePart;
    }
    return result;
}

//====================================================================================================================
//Classes   :GetValue
//Author    :Bucky Hunt
//Abstract  :Used to Get Properties of Object/Json with String Path, Takes In Objects as Well for Multiple Inputs 
//====================================================================================================================
export const GetValue = function (object, path)
{
    if(!(path instanceof Object))
    {
        var value = path.split('.').reduce((accumulator, current) => accumulator[current], object);
    }
    else
    {
        var pathArray = [];

        for (var i = 0; i < path.paths.length; i++)
        {
            pathArray.push(path.paths[i].split('.').reduce((accumulator, current) => accumulator[current], object))
        }
        var value = path.format(...pathArray);
    }
    return value;
}


//====================================================================================================================
//Method    :PromiseFromEvent
//Author    :Bucky Hunt
//Abstract  :Creates Event and Returns Promise for Async Await on Events (Must use document.getElementById();)
//====================================================================================================================
//export const PromiseFromEvent = function (Element, event, targetValue = "")
//{
//    return new Promise((resolve) =>
//    {
//        const listener = ({ target }) =>
//        {
//            if (target.value == targetValue)
//            {
//                Element.removeEventListener(event, listener);
//                resolve();
//            }
//        }
//        Element.addEventListener(event, listener);
//    });
//}



//====================================================================================================================
//Classes   :Body
//Author    :Bucky Hunt
//Abstract  :Used to Format Values for GetValue Function. Sets String Formatting for Inputs to be Assigned to
//====================================================================================================================
//export const Formatter = function ([format, ...string]) {
//    return (...vals) => string.reduce((acc, str, i) => acc + vals[i] + str, format);
//} 

//====================================================================================================================
//Method    :SetupDropZone
//Author    :
//Abstract  :Get Array of Requests to the Server Controller 
//====================================================================================================================
//export const InitDropzone = function (options) 
//{
//    var results;

//    $(`#${options?.id} .dropzone`).each(function () {

//        let dropzoneControl = $(this)[0].dropzone;
//        if (dropzoneControl) {
//            dropzoneControl.destroy();
//        }
//    });

//    $(`#${options?.id} .dropzone`).dropzone({
//        url: '/v1/document/' + (options?.dropZoneId || GetUrlParameter("Id")) + '/upload?objectType=' + encodeURIComponent(options?.type) + '&cloudBucket=' + encodeURIComponent(options?.path) + '&documentPriv=' + options?.priv,
//        uploadMultiple: true,
//        parallelUploads: 10,
//        maxFiles: 10,
//        timeout: 300000,
//        maxFilesize: 30,
//        acceptedFiles: options?.acceptedFiles,
//        autoProcessQueue: true,
//        processing: function () 
//        {
//            //$('#ajaxBusy').modal('show');
//        },
//        success: function (file, response)
//        {
//            results = response;
//            file.previewElement.classList.add("dz-success");
//        },
//        complete: function () 
//        {
//            if(results.MessageList.length == 1)
//            {
//                options?.callBack !== undefined && options?.callBack(results);
//            }
//            //$('#ajaxBusy').modal('hide');
//            this.removeAllFiles();
//        },
//        completemultiple: function ()
//        {
//            if(results.MessageList.length > 1)
//            {
//                options?.callBack !== undefined && options?.callBack(results);
//            }
            
//            this.removeAllFiles();
//        },
//        error: function (file, response) 
//        {
//            this.removeAllFiles();
//            let errMsg = '';
//            if (response.ErrorList) {
//                for (let i in response.ErrorList) {
//                    if (response.ErrorList.hasOwnProperty(i)) {
//                        errMsg += response.ErrorList[i];
//                    }
//                }
//            } else if (response) {
//                errMsg = response;
//            } else {
//                errMsg = "Unknown Server Error";
//            }
//            RDSJS.Common.Alert({
//                alertType: 'error',
//                msg: errMsg,
//                title: 'Failure'
//            });
//            $('#ajaxBusy').modal('hide');
//        }
//    });
//}