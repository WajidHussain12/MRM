//// Function to shuffle the demo data 
//var shuffle = function (str) {
//    return str.split('').sort(function () {
//      return 0.5 - Math.random();
//    }).join('');
//  };

//// For demonstration purposes we first make
//// a huge array of demo data (20 000 items)
//// HEADS UP; for the _.map function i use underscore (actually lo-dash) here
//var mockData = function () {
//    var array = _.map(_.range(1, 20000), function (i) {
//        return {
//          id  : i,
//          text: shuffle('te ststr ing to shuffle') + ' ' + i
//        };
//      });
//    return array;
//  };

$(function () {
  // create demo data
  var dummyData = mockData();
  // set initial value(s)
  $('#e24').val([
    dummyData[75].text
  ]);

  // init select 2
  $('#e24').select2({
    data             : dummyData,
    // init selected from elements value
    initSelection    : function (element, callback) {
      var initialData = [];
      $(element.val().split(",")).each(function () {
        initialData.push({
          id  : this,
          text: this
        });
      });
      callback(initialData);
    },

    // NOT NEEDED: These are just css for the demo data
    dropdownCssClass : 'capitalize',
    containerCssClass: 'capitalize',

    // configure as multiple select
    multiple         : false,

    // NOT NEEDED: text for loading more results
    formatLoadMore   : 'Loading more...',
    
    // query with pagination
    query            : function (q) {
      var pageSize,
        results;
      pageSize = 20; // or whatever pagesize
      results  = [];
      if (q.term && q.term !== "") {
        // HEADS UP; for the _.filter function i use underscore (actually lo-dash) here
        results = _.filter(this.data, function (e) {
          return (e.text.toUpperCase().indexOf(q.term.toUpperCase()) >= 0);
        });
      } else if (q.term === "") {
        results = this.data;
      }
      q.callback({
        results: results.slice((q.page - 1) * pageSize, q.page * pageSize),
        more   : results.length >= q.page * pageSize
      });
    }
  });
});