<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>School Fees Payment</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
        }

        h3 {
            text-align: center;
            margin-bottom: 20px;
        }

        .details {
            width: 60%;
            margin: 0 auto;
        }

        .details p {
            display: flex;
            justify-content: space-between;
            padding: 4px 0;
            font-size: 16px;
        }

        .details p span.label {
            font-weight: bold;
        }

        /* Create custom footer */
        .footer {
            position: fixed;
            bottom: 0px;
            left: 0px;
            right: 0px;
            height: 30px;
            text-align: center;
            font-size: 12px;
            border-top: 1px solid #ddd;
            padding-top: 5px;
        }

        /* Hide everything not needed for print */
        @media print {
            a[href]:after {
                content: none !important;
            }
             header, footer, .no-print {
            display: none !important;
        }
            /* Optional: Hide all default footers */
            @page {
                margin: 0;
            }
        }

    </style>
</head>

<body>
    <h3>School Fees Payment</h3>

    <div class="details">
        @if(isset($payment->student))
            <p><span class="label">@lang('localizationkeys.StudentId'):</span> <span>{{ $payment->promotion->id_card_number }}</span></p>
        @endif
        @if(isset($payment->student))
            <p><span class="label">@lang('localizationkeys.StudentName'):</span> <span> {{ $payment->student->last_name }}</span></p>
        @endif

        @if(isset($payment->class))
            <p><span class="label">@lang('localizationkeys.Grade'):</span> <span>{{ $payment->class->class_name }}</span></p>
        @endif

        @if(isset($payment->section))
            <p><span class="label">@lang('localizationkeys.Section'):</span> <span>{{ $payment->section->section_name }}</span></p>
        @endif

        <p><span class="label">@lang('localizationkeys.PayMonth'):</span> <span>{{ \Carbon\Carbon::parse($payment->payment_date)->format('M-Y') }}</span></p>
        <p><span class="label">@lang('localizationkeys.PayDate'):</span> <span>{{ \Carbon\Carbon::parse($payment->created_at)->format('d-m-Y H:m:s') }}</span></p>

        @if(isset($payment->class->ferry_take_fees) && $payment->class->ferry_take_fees > 0)
            <p><span class="label">@lang('localizationkeys.FerryTakeAmount'):</span> <span>{{ number_format($payment->class->ferry_take_fees) }}</span></p>
        @endif

        @if(isset($payment->class->hostel_stay_fees) && $payment->class->hostel_stay_fees > 0)
            <p><span class="label">@lang('localizationkeys.HostelStayAmount'):</span> <span>{{ number_format($payment->class->hostel_stay_fees) }}</span></p>
        @endif
        <p><span class="label">@lang('localizationkeys.SchoolFeesAmount'):</span> <span>{{ number_format($payment->class->class_fees) }}</span></p>
        <p><span class="label">@lang('localizationkeys.TotalAmount'):</span> <span>{{ number_format($payment->amount) }}</span></p>
        <p><span class="label">@lang('localizationkeys.Method'):</span> <span>{{ $payment->payment_method }}</span></p>
        <p><span class="label">@lang('localizationkeys.ReferenceNo'):</span> <span>{{ $payment->reference_no }}</span></p>
        <p><span class="label">@lang('localizationkeys.Status'):</span> <span>{{ ucfirst($payment->fees_status) }}</span></p>
        <p><span class="label">@lang('localizationkeys.Remarks'):</span> <span>{{ ucfirst($payment->remarks) }}</span></p>
    </div>
    <div class="footer">
    Print Date: {{ date('Y-m-d H:i:s') }}
</div>

    <script>
        window.onload = function() {
            window.print();
        };
    </script>
</body>

</html>
