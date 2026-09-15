<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <title>Teacher Fees Payment</title>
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
    <h3>Teacher Fees Payment</h3>

    <div class="details">
        @if(isset($payment->teacher))
        <p><span class="label">@lang('localizationkeys.Name')</span> <span> {{ $payment->teacher->first_name ?? 'N/A' }}</span></p>
        @endif
         <p><span class="label">@lang('localizationkeys.Position')</span> <span> {{ $payment->teacher->teacher_level ?? 'N/A' }}</span></p>
        @if(isset($payment->payment_for))
        <p><span class="label">@lang('localizationkeys.PaymentFor')</span> <span> {{ \Carbon\Carbon::parse($payment->payment_for)->format('F Y') }}</span></p>
        @endif
        @if(isset($payment->payment_date))
        <p><span class="label">@lang('localizationkeys.PaymentDate')</span> <span>{{ \Carbon\Carbon::parse($payment->payment_date)->format('Y-m-d') }}</span></p>
        @endif
        @if(isset($payment->amount))
        <p><span class="label">@lang('localizationkeys.Amount')</span> <span> {{ number_format($payment->amount) }}</span></p>
        @endif
        @if(isset($payment->fees_status))
        <p><span class="label">@lang('localizationkeys.PaymentStatus')</span> <span> {{ $payment->fees_status }}</span></p>
        @endif
        @if(isset($payment->payment_method))
        <p><span class="label">@lang('localizationkeys.Method')</span> <span> {{ $payment->payment_method }}</span></p>
        @endif
        @if(isset($payment->remarks))
        <p><span class="label">@lang('localizationkeys.Remarks')</span> <span> {{ $payment->remarks }}</span></p>
        @endif
        <p><span class="label">@lang('localizationkeys.CreateAt')</span> <span> {{ \Carbon\Carbon::parse($payment->created_at)->format('Y-m-d H:i:s') }}</span></p>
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
