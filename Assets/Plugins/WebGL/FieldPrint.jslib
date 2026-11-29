mergeInto(LibraryManager.library,{
  SaveFieldPrint: function(data,len,filename) {
    var blob=new Blob([HEAPU8.slice(data,data+len)],{type:"image/png"});
    var url=URL.createObjectURL(blob), a=document.createElement("a");
    a.href=url; a.download=UTF8ToString(filename); document.body.appendChild(a);
    a.click(); a.remove(); setTimeout(function(){URL.revokeObjectURL(url);},30000);
  }
});
