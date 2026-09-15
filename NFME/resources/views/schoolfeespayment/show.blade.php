@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <h2>@lang('localizationkeys.PaymentDetails')</h2>
                <div class="card">
                    <div class="card-body">
                        @if(isset($payment->student))
                            <p><strong>@lang('localizationkeys.Student'):</strong> {{ $payment->student->id_card_number }} -
                                {{ $payment->student->last_name }}</p>
                        @endif
                        <p><strong>@lang('localizationkeys.Month'):</strong>
                            {{ \Carbon\Carbon::parse($payment->payment_date)->format('Y-m') }}</p>
                        <p><strong>@lang('localizationkeys.Amount'):</strong> {{ number_format($payment->amount) }}</p>
                        <p><strong>@lang('localizationkeys.Method'):</strong> {{ $payment->payment_method }}</p>
                        <p><strong>@lang('localizationkeys.ReferenceNo'):</strong> {{ $payment->reference_no }}</p>
                        <p><strong>@lang('localizationkeys.Remarks'):</strong> {{ $payment->remarks }}</p>
                        <p><strong>@lang('localizationkeys.Status'):</strong> {{ ucfirst($payment->fees_status) }}</p>
                        @if($payment->event_image_url)
                            <p><strong>@lang('localizationkeys.EventImage'):</strong> <a href="{{ $payment->event_image_url }}"
                                    target="_blank">@lang('localizationkeys.View')</a></p>
                        @endif
                    </div>
                </div>
                <a href="{{ route('schoolfeespayment.index') }}"
                    class="btn btn-secondary mt-3">@lang('localizationkeys.BackToList')</a>
            </div>
        </div>
@endsection