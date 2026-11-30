function GetFosoulPishnahadGhaymat() {
    debugger;
    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFBId = parseInt($('#HDFNoeFB').val());
    Year = parseInt($('#HDFYear').val());

    var vardata = new Object();
    vardata.NoeFBId = NoeFBId;
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.PaymankarUserId = isKarfarma ? $('#cmbViewPaymankar').val() : null;

    if (isKarfarma && !vardata.PaymankarUserId) {
        $('#fosoulTable tbody').empty();
        return;
    }

    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/GetFosoulPishnahadGhaymat",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            debugger;
            ZaribPishnahadiPaymanKars = response;

            renderTableFosoul(ZaribPishnahadiPaymanKars);

        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });
}


function GetSelectedContractorsForPGh() {

    var barAvordUserId = $('#HDFBarAvordUserID').val();

    $.ajax({
        type: "POST",
        url: "/PishnahadGhaymat/GetSelectedContractorsForPGh",
        data: JSON.stringify({
            barAvordId: barAvordUserId
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {

            var $select = $('#cmbViewPaymankar');

            $select.empty();

            $select.append(
                $('<option>', {
                    value: '',
                    text: 'انتخاب پیمانکار'
                })
            );

            if (!response || response.length === 0) {
                $select.append(
                    $('<option>', {
                        value: '',
                        text: 'پیمانکاری برای این برآورد انتخاب نشده است'
                    })
                );
                return;
            }

            $.each(response, function (index, item) {
                var displayText = item.fullName || '';
                if (item.companyName) displayText += ' - ' + item.companyName;

                $select.append($('<option>', {
                    value: item.userId,
                    text: displayText
                }));
            });

            $select.off('change.pishnahadGhaymat').on('change.pishnahadGhaymat', function () {
                GetFosoulPishnahadGhaymat();
            });

            // تا زمان انتخاب پیمانکار، اطلاعات هیچ شرکتی بارگذاری نمی‌شود.
            $('#fosoulTable tbody').empty();
        },

        error: function (xhr) {
            toastr.error('خطا در دریافت پیمانکاران', 'خطا');
            console.log(xhr.responseText);
        }
    });
}


function setMablaghPishnahadi(Obj, ItemId, Code) {
    debugger;
    txtValue = Obj.value;

    var vardata = new Object();
    vardata.ItemId = ItemId;
    vardata.txtValue = txtValue;
    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/SetMablaghPishnahadi",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            info = response.split('_');
            debugger;
            if (info[0] == "OK") {
                $(Obj).val(formatNumber(parseFloat(txtValue).toFixed(0)));
                Zarib = parseFloat(info[1]);
                $('#tdZaribPaymanKar-' + Code).html(toPersianDigits(formatNumber(Zarib.toFixed(4))));
                toastr.success('مبلغ پیشنهادی پیمانکار بدرستی ثبت گردید', 'موفقیت');
                SumEveryFBOnlyNumber();
            }
        },
        error: function (response) {
            toastr.error('خطا', 'مشکل در ثبت مبلغ پیشنهادی پیمانکار');
        }
    });
}

function setMablaghPishnahadiTajhiz(Obj) {
    debugger;
    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFBId = parseInt($('#HDFNoeFB').val());

    txtValue = Obj.value;
    var vardata = new Object();
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.txtValue = txtValue;
    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/SetMablaghPishnahadiTajhiz",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            info = response.split('_');
            debugger;
            if (info[0] == "OK") {
                $(Obj).val(formatNumber(parseFloat(txtValue).toFixed(0)));
                Zarib = parseFloat(info[1]);
                $('#tdZaribTajhiz').html(formatNumber(Zarib.toFixed(4)));
                SumAll();
                toastr.success('موفقیت', 'مبلغ پیشنهادی پیمانکار بدرستی ثبت گردید');
            }
        },
        error: function (response) {
            toastr.error('خطا', 'مشکل در ثبت مبلغ پیشنهادی پیمانکار');
        }
    });
}


function renderTableFosoul(data) {

    const tbody = $('#fosoulTable tbody');
    tbody.empty();
    data.forEach((item, index) => {

        debugger;
        const rowClass = index % 2 === 0 ? '' : 'table-alt';

        let style = '';
        let tagA = `<a href="#">${item.title}</a>`;

        Id = item.id;


        PishnahadPaymanKar = item.pishnahadPaymanKar == null ? 0 : item.pishnahadPaymanKar;
        ZaribJoz = item.zaribJoz == null ? 0 : item.zaribJoz;


        const mainRow = $(`
		<tr class="${rowClass}" style="${style}">
		<td style="display:none">${item.id}</td>
		
		<td style="text-align:center">
            <span id="tdcode-${item.code}">
			    ${item.radif}
            </span>
		</td>
        <td  colspan="2" style="text-align:right">
               ${tagA}
        </td>
		<td style="text-align:center">
            <span id="tdbaravordFasl-${item.code}">
			    ${formatNumber(item.baravordFasl.toFixed(0))}
            </span>
		</td>
		<td style="text-align:center">
            <span id="tdbaravordFaslBaZarib-${item.code}">
			    ${formatNumber(item.baravordFaslBaZarib.toFixed(0))}
            </span>
		</td>
        <td style="text-align:center;padding:0px">
            <input style="height:100%;border: unset;" onchange="setMablaghPishnahadi(this,'${item.id}','${item.code}')" value="${formatNumber(PishnahadPaymanKar.toFixed(0))}" id="txtMablaghPishnahadi-${item.code}" class="form-control form-control-sm" type="text"/>
		</td>
        <td style="text-align:center">
            <span id="tdZaribPaymanKar-${item.code}">
            	 ${toPersianDigits(formatNumber(ZaribJoz.toFixed(4)))}
            </span>
        </td>
        </tr>

		`);

        tbody.append(mainRow);
    });

        //convertNumbersInPage();

    tbody.on('click', 'input', function (e) {
        this.select();
    });

    tbody.on('keydown', 'input', function (e) {

        if (e.key === 'Enter') {
            e.preventDefault();

            const $elements = tbody.find('input');
            let idx = $elements.index(this);

            let next = null;
            for (let i = idx + 1; i < $elements.length; i++) {
                if (!$elements.eq(i).is(':disabled')) {
                    next = $elements.eq(i);
                    break;
                }
            }

            if (next && next.length) {
                next.focus().select();
            }
            else
                $elements.eq(0).focus().select();
        }
    });


    SumEveryFB(tbody);

    SumAll();
}

function SumEveryFB(tbody) {

    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFB = parseInt($('#HDFNoeFB').val());
    Year = parseInt($('#HDFYear').val());

    var vardata = new Object();
    vardata.NoeFBId = NoeFBId;
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.PaymankarUserId = isKarfarma ? $('#cmbViewPaymankar').val() : null;

    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/GetSumAllFBPishnahadGhaymat",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            SumAllFBPishnahadGhaymats = response;

            $.each(SumAllFBPishnahadGhaymats, function () {

                NoeFBId = this.noeFB;
                FBTitle = this.fbTitle;
                SumBaravordFaslWithoutTajhiz = this.sumBaravordFaslWithoutTajhiz;
                SumBaravordFaslBaZaribWithoutTajhiz = this.sumBaravordFaslBaZaribWithoutTajhiz;
                SumPishnahadPaymanKarWithoutTajhiz = this.sumPishnahadPaymanKarWithoutTajhiz;
                SumZaribJozWithoutTajhiz = this.sumZaribJozWithoutTajhiz;
                trJamWithoutTajhiz = `
                        <tr id="trJamWithoutTajhiz" style="background-color:#dfd9d9;text-align: center;">
                            <td id="tdNoeFB" style="display:none">${NoeFBId}</td>
                            <td></td>
                            <td  colspan="2" style="text-align:right; font-weight:bold;">
                                <span style="font-size: 15px;padding-right: 30px;color: #1e27b5;">
                                    مبلغ و ضرایب پیشنهادی جزء برای هر فصل فهرست بها - ${FBTitle} 
                                </span>
                            </td>
                            <td id="tdJamKolWithoutTajhiz-${NoeFBId}">${formatNumber(SumBaravordFaslWithoutTajhiz.toFixed(0))}</td>
                            <td id="tdJamKolWithZarayebWithoutTajhiz-${NoeFBId}">${formatNumber(SumBaravordFaslBaZaribWithoutTajhiz.toFixed(0))}</td>
                            <td id="tdJamMablaghPishnahadiWithoutTajhiz-${NoeFBId}">${formatNumber(SumPishnahadPaymanKarWithoutTajhiz.toFixed(0))}</td>
                            <td id="tdJamZaribWithoutTajhiz-${NoeFBId}"></td>
                        </tr>`

                tbody.append(trJamWithoutTajhiz);

            });

            SumTajhiz(tbody);

        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });
}
function SumEveryFBOnlyNumber() {

    debugger;
    CompanyId = $('#HDFCompanyID').val();

    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFB = parseInt($('#HDFNoeFB').val());
    Year = parseInt($('#HDFYear').val());

    var vardata = new Object();
    vardata.NoeFBId = NoeFBId;
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.PaymankarUserId = isKarfarma ? $('#cmbViewPaymankar').val() : null;

    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/GetSumAllFBPishnahadGhaymat",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            debugger;

            SumAllFBPishnahadGhaymats = response;

            $.each(SumAllFBPishnahadGhaymats, function () {
                debugger;

                NoeFBId = this.noeFB;
                //FBTitle = this.fbTitle;
                SumBaravordFaslWithoutTajhiz = this.sumBaravordFaslWithoutTajhiz;
                SumBaravordFaslBaZaribWithoutTajhiz = this.sumBaravordFaslBaZaribWithoutTajhiz;
                SumPishnahadPaymanKarWithoutTajhiz = this.sumPishnahadPaymanKarWithoutTajhiz;
                SumZaribJozWithoutTajhiz = this.sumZaribJozWithoutTajhiz;

                $(`#tdJamMablaghPishnahadiWithoutTajhiz-${NoeFBId}`).html(formatNumber(SumPishnahadPaymanKarWithoutTajhiz.toFixed(0)));
                SumAll();
                //$(`#tdJamZaribWithoutTajhiz-${NoeFBId}`).html(formatNumber(SumZaribJozWithoutTajhiz.toFixed(4)));
            });


        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });

    //tbody.append(mainRow);
}

function SumAll() {

    debugger;
    BarAvordUserId = $('#HDFBarAvordUserID').val();
    Year = parseInt($('#HDFYear').val());

    var vardata = new Object();
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.PaymankarUserId = isKarfarma ? $('#cmbViewPaymankar').val() : null;

    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/GetSumAllWithTajhiz",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            debugger;
            SumBaravordFaslTajhiz = response.sumBaravordFaslTajhiz;
            SumBaravordFaslBaZaribTajhiz = response.sumBaravordFaslBaZaribTajhiz;
            SumPishnahadPaymanKarTajhiz = response.sumPishnahadPaymanKarTajhiz;
            SumZaribJozTajhiz = response.sumZaribJozTajhiz;

            $('#tdJamKol').html(formatNumber(SumBaravordFaslTajhiz.toFixed(0)));
            $('#tdJamKolWithZarayeb').html(formatNumber(SumBaravordFaslBaZaribTajhiz.toFixed(0)));
            $('#tdJamMablaghPishnahadi').html(formatNumber(SumPishnahadPaymanKarTajhiz.toFixed(0)));
            $('#tdJamZarib').html(formatNumber(SumZaribJozTajhiz.toFixed(4)));
           
        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });

    //tbody.append(mainRow);
}

function SumTajhiz(tbody) {

    debugger;
    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFB = parseInt($('#HDFNoeFB').val());
    Year = parseInt($('#HDFYear').val());

    var vardata = new Object();
    vardata.NoeFBId = NoeFBId;
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.PaymankarUserId = isKarfarma ? $('#cmbViewPaymankar').val() : null;

    $.ajax({
        type: "post",
        url: "/PishnahadGhaymat/GetSumTajhizKargah",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            FBTajhiz = response.fbTajhiz;
            PishnahadTajhiz = response.pishnahadTajhiz;
            debugger;
            SumBaravordFaslTajhiz = FBTajhiz.sumBaravordFaslTajhiz;
            SumBaravordFaslBaZaribTajhiz = FBTajhiz.sumBaravordFaslBaZaribTajhiz;

            SumPishnahadPaymanKarTajhiz = PishnahadTajhiz.pishnahadPaymanKarTajhiz == null ? 0 : PishnahadTajhiz.pishnahadPaymanKarTajhiz;
            SumZaribJozTajhiz = PishnahadTajhiz.zaribJozTajhiz == null ? 0 : PishnahadTajhiz.zaribJozTajhiz;

            trJamTajhiz = `
             <tr id="trJamWithoutTajhiz" style="background-color:#dfd9d9;text-align: center;">
                            <td></td>
                            <td  colspan="2" style="text-align:right; font-weight:bold;">
                                <span style="font-size: 15px;padding-right: 30px;color: #1e27b5;">
                                    مبلغ پیشنهادی جزء تجهیزوبرچیدن کارگاه
                                </span>
                            </td>
                            <td id="tdJamKolTajhiz">${formatNumber(SumBaravordFaslTajhiz.toFixed(0))}</td>
                            <td id="tdJamKolWithZarayebTajhiz">${formatNumber(SumBaravordFaslBaZaribTajhiz.toFixed(0))}</td>
                            <td id="tdMablaghPishnahadiTajhiz">
                                <input style="height:100%;border: unset;" onchange="setMablaghPishnahadiTajhiz(this)" value="${formatNumber(SumPishnahadPaymanKarTajhiz.toFixed(0))}" id="txtMablaghPishnahadiTajhiz-${BarAvordUserId}" class="form-control form-control-sm" type="text"/>
                            </td>
                            <td id="tdZaribTajhiz">${formatNumber(SumZaribJozTajhiz.toFixed(4))}</td>
                        </tr>`

            tbody.append(trJamTajhiz);

            //SumAll();

        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });

    //tbody.append(mainRow);
}

function GetBarAvord(ItemId, Code, faslName) {
    BarAvordUserId = $('#HDFBarAvordUserID').val();
    NoeFB = parseInt($('#HDFNoeFB').val());
    Year = parseInt($('#HDFYear').val());
    var vardata = new Object();
    vardata.Id = ItemId;
    vardata.NoeFBId = NoeFBId;
    vardata.Year = Year;
    vardata.BarAvordUserId = BarAvordUserId;
    vardata.ShomarehFasl = Code;
    $.ajax({
        type: "post",
        url: "/ShowBarAvordUser/GetUserBarAvord",
        data: JSON.stringify(vardata),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            userBarAvordOutPut = response.userBarAvordOutPut;
            lstItemFBStars = response.lstItemFBStars;
            //$('#aView').click();
            //$('#ModalTitle').text('فصل  ' + Code +'  -  '+faslName);
            renderTable(userBarAvordOutPut, lstItemFBStars, Code, ItemId, faslAsli);
        },
        error: function (response) {
            toastr.error('خطا', 'خطا');
        }
    });
}

function formatNumber(num) {
    if (num == null) return '';
    if (num == 0) return '';
    if (isNaN(num)) return '';
    return Number(num).toLocaleString('fa-IR'); // یا 'en-US' برای کاما
}
function toPersianDigits(num) {
    if (num == null) return '';
    return num.toString().replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
}

function convertNumbersInPage() {
    $('*').each(function () {
        if (this.children.length === 0 && this.nodeType === 1) {
            const originalText = $(this).text();
            const convertedText = toPersianDigits(originalText);
            if (originalText !== convertedText) {
                $(this).text(convertedText);
            }
        }
    });
}
